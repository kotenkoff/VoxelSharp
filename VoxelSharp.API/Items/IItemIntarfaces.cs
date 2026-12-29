namespace VoxelSharp.API.Items;

public interface IItemOnUse
{
    ItemUseResult OnUse(ItemUseArgs args);
}

public interface IItemOnUseOnBlock
{
    ItemUseResult OnUseOnBlock(ItemUseArgs args);
}