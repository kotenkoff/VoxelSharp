namespace VoxelSharp.API.World;

public interface ITerrainGenerator
{
    public void Generate(ITerrainContext context);
}

public interface ITerrainNoise
{
    public float GetNoise(float x, float y);
}

public interface ITerrainContext
{
    int ChunkPosX { get; }
    int ChunkPosZ { get; }
    int ChunkSizeX { get; }
    int ChunkSizeY { get; }
    int ChunkSizeZ { get; }
    
    public ITerrainNoise HeightNoise { get; }
    public ITerrainNoise BiomeNoise { get; }
    public int Seed { get; }
    
    void SetBlock(int lx, int ly, int lz, ushort blockId);
    ushort GetBlock(int lx, int ly, int lz);
}