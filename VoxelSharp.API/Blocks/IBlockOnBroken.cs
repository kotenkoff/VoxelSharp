using VoxelSharp.API.Core;

namespace VoxelSharp.API.Blocks;

public interface IBlockOnBroken
{
    public void OnBroken(BlockPos pos);
}