using Serilog;
using Tedd.FastNoise;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.World;

namespace VoxelSharp.World;

internal static class WorldGenerator
{
    private static NoiseGenerator _heightNoise = new() { NoiseType = NoiseType.OpenSimplex2 };
    private static NoiseGenerator _biomeNoise = new() { NoiseType = NoiseType.OpenSimplex2 };

    private const int Seed = 1337;

    public static void GenerateFallback(Chunk chunk)
    {
        if (BlockRegistry.IsZeroRegistered())
        {
            Log.Error("[WORLD GENERATOR]: Нет блоков для генерации");
            return;
        }

        for (int x = 0; x < Chunk.SIZE_X; x++)
        {
            for (int z = 0; z < Chunk.SIZE_Z; z++)
            {
                chunk.Set(x, 0, z, 1);
            }
        }
    }
    
    public static void GenerateTerrain(Chunk chunk)
    {
        
        var gen = WorldGeneration.GetTerrainGenerator();
        if (gen == null)
        {
            GenerateFallback(chunk);
            return;
        }

        var ctx = new ChunkContext(chunk, new TerrainNoiseGenerator(_heightNoise),
            new TerrainNoiseGenerator(_biomeNoise), Seed);
        gen.Generate(ctx);
    }
}