using VoxelSharp.API.Core;

namespace VoxelSharp.API.Items;

public readonly record struct ItemStack(Identifier ItemId, int Count)
{
    bool IsEmpty => Count <= 0;
}