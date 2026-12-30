using System.Collections.Concurrent;
using System.Numerics;
using Raylib_cs;
using Serilog;
using VoxelSharp.API;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Data;
using VoxelSharp.API.Events;
using VoxelSharp.API.Items;
using VoxelSharp.API.Player;
using VoxelSharp.API.UI;
using VoxelSharp.API.World;
using VoxelSharp.UI;

namespace VoxelSharp.World;

internal class World(UiManager uiManager) : IWorldAccess
{
    public readonly ConcurrentDictionary<ChunkPos, Chunk> Chunks = new();
    
    private readonly ConcurrentDictionary<BlockPos, IBlockData> _blocksData = new();
    private readonly Dictionary<BlockPos, ITickingBlockData> _activeTickers = new();
    private readonly ConcurrentDictionary<ChunkPos, byte> _dirtyChunks = new();

    public readonly List<ItemEntity> ItemEntities = new();

    public readonly Identifier BlockAir = Identifier.Parse("core:air");
    
    private ChunkPos _lastCenter = new(int.MinValue, int.MinValue);

    public bool AnyUiOpen => uiManager.HasActiveScreen;


    public Chunk GetOrCreate(ChunkPos pos) => Chunks.GetOrAdd(pos, p => new Chunk(p));

    /// <summary>Ставит указанный блок по указанной позиции. Помечает чанк "грязным" для сохранения.</summary>
    /// <param name="wx">Позиция по X в мировых координатах.</param>
    /// <param name="wy">Позиция по Y в мировых координатах.</param>
    /// <param name="wz">Позиция по Z в мировых координатах.</param>
    /// <param name="loc">Имя блока.</param>
    /// <param name="allowDrop">Дропать ли предмет?</param>
    public void SetBlock(int wx, int wy, int wz, Identifier loc, bool allowDrop = false)
    {
        var oldBlockId = GetBlock(wx, wy, wz);
        var pos = new BlockPos(wx, wy, wz);

        if (loc == BlockAir)
        {
            // Ломание
            if (oldBlockId != 0 && BlockRegistry.TryGetBlockDefinition(oldBlockId, out var oldDef))
            {
                var args = new BlockBrokenArgs()
                {
                    Block = oldDef!,
                    BlockId = oldDef!.Name,
                    Position = pos
                };
                ModEvents.InvokeBlockBroken(args);
                if (args.Cancel) return;
                if (!args.Handled)
                {
                    oldDef.OnBroken?.OnBroken(args.Position);
                    if (oldDef.DropsItem is not null && allowDrop)
                        ItemEntities.Add(new ItemEntity()
                        {
                            Position = new Vector3(wx + .5f,  wy + .5f, wz + .5f),
                            Stack = new ItemStack(oldDef.DropsItem.Value, 1),
                            Age = 0
                        });
                }
                if (oldDef.DataId != null) RemoveBlockData(pos);
            }
        }
        else
        {
            // Постановка
            if (!BlockRegistry.TryGetId(loc, out var newId) ||
                !BlockRegistry.TryGetBlockDefinition(newId, out var newDef)) return;

            if (oldBlockId != 0 && BlockRegistry.TryGetBlockDefinition(oldBlockId, out var oldDef))
            {
                oldDef!.OnBroken?.OnBroken(pos);
                if (oldDef.DataId != null)
                {
                    DeactivateBlock(pos);
                    RemoveBlockData(pos);
                }
            }

            var args = new BlockPlacedArgs()
            {
                Block = newDef!,
                BlockId = newDef!.Name,
                Position = pos
            };
            ModEvents.InvokeBlockPlaced(args);
            newDef.OnPlaced?.OnPlaced(args.Position);
            if (newDef.DataId != null && DataRegistry.TryCreate(newDef.DataId.Value, out var data))
                SetBlockData(pos, data);
        }
        
        SetBlockSimple(wx, wy, wz,
            loc == BlockAir ? (ushort)0 : BlockRegistry.TryGetId(loc, out var id) ? id : (ushort)0);
        
         
        
        int lx = wx - Utils.FloorDiv(wx, Chunk.SIZE_X) * Chunk.SIZE_X;
        int lz = wz - Utils.FloorDiv(wz, Chunk.SIZE_Z) * Chunk.SIZE_Z;
        var cpos = new ChunkPos(Utils.FloorDiv(wx, Chunk.SIZE_X), Utils.FloorDiv(wz, Chunk.SIZE_Z));
        
        _dirtyChunks.TryAdd(cpos, 0);
        if (lx == 0) _dirtyChunks.TryAdd(new ChunkPos(cpos.X - 1, cpos.Z), 0);
        if (lx == 15) _dirtyChunks.TryAdd(new ChunkPos(cpos.X + 1, cpos.Z), 0);
        if (lz == 0) _dirtyChunks.TryAdd(new ChunkPos(cpos.X, cpos.Z - 1), 0);
        if (lz == 15) _dirtyChunks.TryAdd(new ChunkPos(cpos.X, cpos.Z + 1), 0);
    }

    private void SetBlockSimple(int wx, int wy, int wz, ushort id)
    {
        if (wy < 0 || wy >= Chunk.SIZE_Y) return;
        var cpos = new ChunkPos(Utils.FloorDiv(wx, Chunk.SIZE_X), Utils.FloorDiv(wz, Chunk.SIZE_Z));
        var chunk = GetOrCreate(cpos);
        
        int lx = wx - cpos.X * Chunk.SIZE_X;
        int lz = wz - cpos.Z * Chunk.SIZE_Z;

        chunk.Set(lx, wy, lz, id);
        //chunk.IsDirty = true;
    }

    public ushort GetBlock(int wx, int wy, int wz)
    {
        if (wy < 0 || wy >= Chunk.SIZE_Y) return 0;
        var cpos = new ChunkPos(Utils.FloorDiv(wx, Chunk.SIZE_X), Utils.FloorDiv(wz, Chunk.SIZE_Z));
        if (!Chunks.TryGetValue(cpos, out var chunk)) return 0;
        return chunk.Get(wx - cpos.X * Chunk.SIZE_X, wy, wz - cpos.Z * Chunk.SIZE_Z);
    }


    public Identifier GetBlock(BlockPos pos)
    {
        return BlockRegistry.TryGetBlockDefinition(GetBlock(pos.X, pos.Y, pos.Z), out var def)
            ? def!.Name
            : BlockAir;
    }

    public BlockDefinition? GetBlockDefinition(BlockPos pos)
    {
        BlockRegistry.TryGetBlockDefinition(GetBlock(pos.X, pos.Y, pos.Z), out var def);
        return def;
    }

    public void SetBlock(BlockPos pos, Identifier block, bool allowDrop) => SetBlock(pos.X, pos.Y, pos.Z, block, allowDrop);
    public void SetBlock(BlockPos pos, Identifier block) => SetBlock(pos, block, false);

    public bool TryGetBlockData<T>(BlockPos pos, out T data) where T : class, IBlockData
    {
        if (_blocksData.TryGetValue(pos, out var raw) && raw is T typed)
        {
            data = typed;
            return true;
        }
        data = null!;
        return false;
    }

    public void SetBlockData(BlockPos pos, IBlockData data)
    {
        _blocksData[pos] = data;
        if (data is ITickingBlockData ticker)
            _activeTickers[pos] = ticker;
    }

    public void RemoveBlockData(BlockPos pos) => _blocksData.Remove(pos, out _);


    public void ActivateBlock(BlockPos pos)
    {
        if (_blocksData.TryGetValue(pos, out var data) && data is ITickingBlockData ticker)
            _activeTickers[pos] = ticker;
    }

    public void DeactivateBlock(BlockPos pos) => _activeTickers.Remove(pos);

    public void TickActiveBlocks(float dt)
    {
        var keys = _activeTickers.Keys.ToArray();   // Копия - не менять словарь в цикле
        foreach (var pos in keys)
        {
            if (!_activeTickers.TryGetValue(pos, out var ticker)) continue;

            bool keepTicking = ticker.OnTick(this, pos, dt);
            if (!keepTicking)
                _activeTickers.Remove(pos);
        }
    }
    
    
    public void UpdateChunks(Vector3 playerPos, int radius, ConcurrentQueue<ChunkPos> rebuildQueue,
        Dictionary<ChunkPos, Mesh> meshes)
    {
        var center = ChunkPos.FromWorld(playerPos.X, playerPos.Z);
        if (center == _lastCenter) return;
        
        for (int dz = -radius; dz <= radius; dz++)
        for (int dx = -radius; dx <= radius; dx++)
        {
            var pos = new ChunkPos(center.X + dx, center.Z + dz);
            bool isNew = false;
            Chunks.GetOrAdd(pos, p =>
            {
                isNew = true;
                var chunk = new Chunk(p);
                if (!SaveSystem.TryLoadChunk(chunk, this))
                    WorldGenerator.GenerateTerrain(chunk);
                return chunk;
            });
            if (isNew) rebuildQueue.Enqueue(pos);
        }    
        
        // Выгрузка чанков вне нового радиуса
        List<ChunkPos> toRemove = new();
        foreach (var pos in Chunks.Keys)
        {
            int dx = Math.Abs(pos.X - center.X);
            int dz = Math.Abs(pos.Z - center.Z);
            if (dx > radius || dz > radius) toRemove.Add(pos);
        }

        foreach (var pos in toRemove)
        {
            if (Chunks.TryGetValue(pos,  out var chunk))
            {
                SaveSystem.SaveChunk(chunk, GetBlockDataInChunk(pos));
                RemoveBlockDataInChunk(pos);
                Chunks.TryRemove(pos, out _);
            }
            
            
            if (meshes.TryGetValue(pos, out var mesh))
            {
                Raylib.UnloadMesh(mesh);
                meshes.Remove(pos);
            }
        }
        
        _lastCenter = center;
    }

    public void FlushDirtyChunks(ConcurrentQueue<ChunkPos> into)
    {
        foreach (var pos in _dirtyChunks.Keys)
            if (_dirtyChunks.TryRemove(pos, out var chunk))
                into.Enqueue(pos);
    }


    private Player.Player _player = null!;
    public void SetPlayer(Player.Player player) => _player = player;
    public IPlayer GetPlayer() => _player;

    public void OpenScreen(IUiScreen screen) => uiManager.Open(screen);


    public IEnumerable<((int lx, int ly, int lz), IBlockData)> GetBlockDataInChunk(ChunkPos cpos)
    {
        if (!Chunks.TryGetValue(cpos, out var chunk)) yield break;

        foreach (var blockPos in _blocksData.Keys)
        {
            int lx = blockPos.X - cpos.X * Chunk.SIZE_X;
            int ly = blockPos.Y;
            int lz = blockPos.Z - cpos.Z * Chunk.SIZE_Z;
            
            if (chunk.Get(lx, ly, lz) != 0)
            {
                yield return ((lx, ly, lz), _blocksData[blockPos]);
            }
        }
    }

    private void RemoveBlockDataInChunk(ChunkPos cpos)
    {
        foreach (var blockPos in _blocksData.Keys.ToArray())
        {
            int chunkX = Utils.FloorDiv(blockPos.X, Chunk.SIZE_X);
            int chunkZ = Utils.FloorDiv(blockPos.Z, Chunk.SIZE_Z);
            if (chunkX == cpos.X && chunkZ == cpos.Z)
                _blocksData.TryRemove(blockPos, out _);
        }
    }
}
