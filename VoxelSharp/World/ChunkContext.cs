using Tedd.FastNoise;
using VoxelSharp.API.World;

namespace VoxelSharp.World;

internal class ChunkContext(Chunk chunk, ITerrainNoise height, ITerrainNoise biome, int seed) : ITerrainContext
{
    public int ChunkPosX { get; } = chunk.Pos.X;
    public int ChunkPosZ { get; } = chunk.Pos.Z;
    public int ChunkSizeX => Chunk.SIZE_X;
    public int ChunkSizeY => Chunk.SIZE_Y;
    public int ChunkSizeZ => Chunk.SIZE_Z;
    
    public ITerrainNoise HeightNoise => height;
    public ITerrainNoise BiomeNoise => biome;
    public int Seed => seed;

    public void SetBlock(int lx, int ly, int lz, ushort blockId) => chunk.Set(lx, ly, lz, blockId);

    public ushort GetBlock(int lx, int ly, int lz) => chunk.Get(lx, ly, lz);
}

public class TerrainNoiseGenerator(NoiseGenerator noise) : ITerrainNoise
{
    public float GetNoise(float x, float y)
    {
        return noise.GetNoise(x, y);
    }
}