using System.Collections.Concurrent;
using System.Numerics;
using Raylib_cs;
using Serilog;
using VoxelSharp.API;
using VoxelSharp.API.Blocks;

namespace VoxelSharp.World;

internal class World
{
    public ConcurrentDictionary<ChunkPos, Chunk> Chunks = new();
    
    private ChunkPos _lastCenter = new(int.MinValue, int.MinValue);
    
    public Chunk GetOrCreate(ChunkPos pos) => Chunks.GetOrAdd(pos, p => new Chunk(p));


    /// <summary>Ставит указанный блок по указанной позиции.</summary>
    /// <param name="wx">Позиция по X в мировых координатах.</param>
    /// <param name="wy">Позиция по Y в мировых координатах.</param>
    /// <param name="wz">Позиция по Z в мировых координатах.</param>
    /// <param name="loc">Имя блока.</param>
    /// <param name="dirtyChunks">Очередь для "грязных" чанков.</param>
    public void SetBlock(int wx, int wy, int wz, ResourceLocation loc, ConcurrentQueue<ChunkPos> dirtyChunks)
    {
        SetBlockSimple(wx, wy, wz,
            loc == Vanilla.BlockAir ? (ushort)0 : BlockRegistry.TryGetId(loc, out var id) ? id : (ushort)0);
        
        int lx = wx - Utils.FloorDiv(wx, Chunk.SIZE_X) * Chunk.SIZE_X;
        int lz = wz - Utils.FloorDiv(wz, Chunk.SIZE_Z) * Chunk.SIZE_Z;
        var cpos = new ChunkPos(Utils.FloorDiv(wx, Chunk.SIZE_X), Utils.FloorDiv(wz, Chunk.SIZE_Z));
        
        dirtyChunks.Enqueue(cpos);
        if (lx == 0) dirtyChunks.Enqueue(new ChunkPos(cpos.X - 1, cpos.Z));
        if (lx == 15) dirtyChunks.Enqueue(new ChunkPos(cpos.X + 1, cpos.Z));
        if (lz == 0) dirtyChunks.Enqueue(new ChunkPos(cpos.X, cpos.Z - 1));
        if (lz == 15) dirtyChunks.Enqueue(new ChunkPos(cpos.X, cpos.Z + 1));
    }

    private void SetBlockSimple(int wx, int wy, int wz, ushort id)
    {
        if (wy < 0 || wy >= Chunk.SIZE_Y) return;
        var cpos = new ChunkPos(Utils.FloorDiv(wx, Chunk.SIZE_X), Utils.FloorDiv(wz, Chunk.SIZE_Z));
        var chunk = GetOrCreate(cpos);
        
        int lx = wx - cpos.X * Chunk.SIZE_X;
        int lz = wz - cpos.Z * Chunk.SIZE_Z;

        var before = chunk.Get(lx, wy, lz);
        chunk.Set(lx, wy, lz, id);
        var after = chunk.Get(lx, wy, lz);
        Log.Debug("SetBlock ({X},{Y},{Z}) {Before}→{After}", wx, wy, wz, before, after);
    }

    public ushort GetBlock(int wx, int wy, int wz)
    {
        if (wy < 0 || wy >= Chunk.SIZE_Y) return 0;
        var cpos = new ChunkPos(Utils.FloorDiv(wx, Chunk.SIZE_X), Utils.FloorDiv(wz, Chunk.SIZE_Z));
        if (!Chunks.TryGetValue(cpos, out var chunk)) return 0;
        return chunk.Get(wx - cpos.X * Chunk.SIZE_X, wy, wz - cpos.Z * Chunk.SIZE_Z);
    }


    public void UpdateChunks(Vector3 camPos, int radius, ConcurrentQueue<ChunkPos> rebuildQueue,
        Dictionary<ChunkPos, Mesh> meshes)
    {
        var center = ChunkPos.FromWorld(camPos.X, camPos.Z);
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
                if (!SaveSystem.TryLoadChunk(chunk))
                    WorldGenerator.GenerateFlat(chunk);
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
            if (Chunks.TryRemove(pos, out var chunk))
                SaveSystem.SaveChunk(chunk);

            if (meshes.TryGetValue(pos, out var mesh))
            {
                Raylib.UnloadMesh(mesh);
                meshes.Remove(pos);
            }
        }
        
        _lastCenter = center;
    }
}