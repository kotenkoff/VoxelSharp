using VoxelSharp.API.Core;
using VoxelSharp.API.World;

namespace VoxelSharp.API.Blocks;

public interface IBlockOnBroken
{
    public void OnBroken(BlockPos pos);
}

public interface IBlockOnPlaced
{
    public void OnPlaced(BlockPos pos);
}

public interface IBlockOnInteract
{
    void OnInteract(IWorldAccess world, BlockPos pos);
}