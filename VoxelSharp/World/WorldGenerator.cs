using VoxelSharp.API.Blocks;

namespace VoxelSharp.World;

internal static class WorldGenerator
{
    public static void GenerateFlat(Chunk chunk)
    {
        for (int z = 0; z < Chunk.SIZE; z++)
        for (int x = 0; x < Chunk.SIZE; x++)
            chunk.Set(x, 0, z, BlockRegistry.TryGetId(Vanilla.BlockTest2, out var id) ? id : (ushort)0);
    }
    
    public static void GenerateTerrain(Chunk chunk)
    {
        throw new NotImplementedException();
    }
}