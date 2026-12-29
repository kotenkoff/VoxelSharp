using VoxelSharp.API.Core;
using VoxelSharp.API.Items;
using VoxelSharp.API.World;

namespace VoxelSharp.API.Data;

public interface IBlockContainer
{
    Inventory GetInventory(IWorldAccess world, BlockPos pos);
}