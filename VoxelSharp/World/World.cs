using System.Collections.Concurrent;
using VoxelSharp.API;

namespace VoxelSharp.World;

internal class World
{
    public ConcurrentDictionary<ChunkPos, Chunk> Chunks = new();
    
    public Chunk GetOrCreate(ChunkPos pos) => Chunks.GetOrAdd(pos, p => new Chunk(p));


    /// <summary>Ставит указанный блок по указанной позиции.</summary>
    /// <param name="wx">Позиция по X в мировых координатах.</param>
    /// <param name="wy">Позиция по Y в мировых координатах.</param>
    /// <param name="wz">Позиция по Z в мировых координатах.</param>
    /// <param name="loc">Имя блока.</param>
    /// <param name="queue">Очередь для фоновой загрузки.</param>
    public void SetBlock(int wx, int wy, int wz, ResourceLocation loc, ConcurrentQueue<ChunkPos> queue)
    {
        
    }
}