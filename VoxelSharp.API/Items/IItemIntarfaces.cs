using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.World;

namespace VoxelSharp.API.Items;

public interface IItemOnMine
{
    float ModifySpeed(BlockDefinition block, float baseSpeed);
}

public interface IItemOnBlockBroken
{
    void OnBlockBroken(IWorldAccess world, BlockPos pos, BlockDefinition blockDef);
}

public interface IItemOnUse
{
    void OnUse(IWorldAccess world, BlockPos pos);
}