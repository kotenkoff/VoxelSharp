namespace VoxelSharp.API.Core;

public readonly record struct BlockPos(int X, int Y, int Z)
{
    public BlockPos Add(int dx, int dy, int dz)
    {
        return new BlockPos(X + dx, Y + dy, Z + dz);
    }
}