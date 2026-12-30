namespace VoxelSharp.API.World;

public static class WorldGeneration
{
    private static ITerrainGenerator? _generator;
    
    public static void RegisterTerrainGenerator(ITerrainGenerator generator)
        =>  _generator = generator;

    public static ITerrainGenerator? GetTerrainGenerator() => _generator;
}