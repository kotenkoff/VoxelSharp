namespace VoxelSharp.World;

internal readonly record struct ChunkPos(int X, int Z)
{
    public static ChunkPos FromWorld(float worldX, float worldZ) =>
        new((int)MathF.Floor(worldX / Chunk.SIZE_X), (int)MathF.Floor(worldZ / Chunk.SIZE_Z));
}

internal static class Utils
{
    public static int FloorDiv(int a, int b) => a >= 0 ? a / b : (a - b + 1) / b;
}