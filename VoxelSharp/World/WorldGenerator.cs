using Serilog;
using Tedd.FastNoise;
using VoxelSharp.API.Blocks;

namespace VoxelSharp.World;

internal static class WorldGenerator
{
    private static NoiseGenerator _noise = new() { NoiseType = NoiseType.OpenSimplex2 };
    
    public static void GenerateFlat(Chunk chunk)
    {
        var stoneId = BlockRegistry.TryGetId(Vanilla.BlockTest2, out var stone) ? stone : (ushort)0;
        var dirtId = BlockRegistry.TryGetId(Vanilla.BlockDirty, out var dirt) ? dirt : (ushort)0;
        var grassId = BlockRegistry.TryGetId(Vanilla.BlockTest1, out var grass) ? grass : (ushort)0;
        
        for (int z = 0; z < Chunk.SIZE_Z; z++)
        for (int x = 0; x < Chunk.SIZE_X; x++)
        {
            float heightNoise = _noise.GetNoise(x + chunk.Pos.X * Chunk.SIZE_X, z + chunk.Pos.Z * Chunk.SIZE_Z);
            int height = 64 + (int)(heightNoise * 20);
            height = Math.Clamp(height, 1, Chunk.SIZE_Y - 1);

            for (int y = 0; y <= height; y++)
            {
                if (y < height - 3) chunk.Set(x, y, z, stoneId);
                else if (height - 3 <= y && y < height) chunk.Set(x, y, z, dirtId);
                else if (y == height) chunk.Set(x, y, z, grassId);
            }
        }
    }
    
    public static void GenerateTerrain(Chunk chunk)
    {
        throw new NotImplementedException();
    }
}