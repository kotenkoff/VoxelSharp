using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.World;

namespace VoxelSharp.API.Items;

public interface IItemOnUse
{
    ItemUseResult OnUse(ItemUseArgs args);
}

public interface IItemOnUseOnBlock
{
    ItemUseResult OnUseOnBlock(ItemUseArgs args);
}