namespace VoxelSharp.World;

internal readonly record struct ChunkPos(int X, int Z)
{
    public static ChunkPos FromWorld(float worldX, float worldZ) =>
        new ChunkPos((int)MathF.Floor(worldX), (int)MathF.Floor(worldZ));
}

internal static class Utils
{
    public static int FloorDiv(int a, int b) => a >= 0 ? a / b : (a - b + 1) / b;
}