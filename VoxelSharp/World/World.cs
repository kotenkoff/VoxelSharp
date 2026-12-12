using System.Collections.Concurrent;
using System.Numerics;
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
        throw new NotImplementedException();
    }


    public void UpdateChunks(Vector3 camPos, int radius, ConcurrentQueue<ChunkPos> rebuildQueue,
        Dictionary<ChunkPos, Chunk> meshes)
    {
        var center = ChunkPos.FromWorld(camPos.X, camPos.Z);
        if (center == _lastCenter) return;
    }
}