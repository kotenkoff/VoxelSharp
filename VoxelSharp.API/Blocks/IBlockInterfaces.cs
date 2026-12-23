using VoxelSharp.API.Core;
using VoxelSharp.API.Items;
using VoxelSharp.API.World;

namespace VoxelSharp.API.Blocks;

public interface IBlockContainer
{
    Inventory GetInventory(IWorldAccess world, BlockPos pos);
}