using System.Collections.Concurrent;
using System.Numerics;
using Raylib_cs;
using VoxelSharp.API;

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
    /// <param name="queue">Очередь для "грязных" чанков.</param>
    public void SetBlock(int wx, int wy, int wz, ResourceLocation loc, ConcurrentQueue<ChunkPos> queue)
    {
    }

    public ushort GetBlock(int wx, int wy, int wz)
    {
        if (wy < 0 || wy >= Chunk.SIZE) return 0;
        var cpos = new ChunkPos(Utils.FloorDiv(wx, Chunk.SIZE), Utils.FloorDiv(wz, Chunk.SIZE));
        if (!Chunks.TryGetValue(cpos, out var chunk)) return 0;
        return chunk.Get(wx - cpos.X * Chunk.SIZE, wy, wz - cpos.Z * Chunk.SIZE);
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