using System.Numerics;
using VoxelSharp.API.Core;
using VoxelSharp.API.World;

namespace VoxelSharp.API.Items;

public class ItemUseArgs
{
    /// <summary>World</summary>
    public required IWorldAccess World { get; init; }
    /// <summary>The block the player is looking at (if any). <c>null</c> for <see cref="IItemOnUse.OnUse"/> (in air).</summary>
    public BlockPos? TargetBlock { get; init; }
    /// <summary>Face normal (if applicable). <c>null</c> for <see cref="IItemOnUse.OnUse"/>.</summary>
    public Vector3? TargetNormal { get; init; }
    /// <summary>ID of the item being used.</summary>
    public Identifier ItemId { get; init; }
    /// <summary>The stack itself</summary>
    public ItemStack Stack { get; init; }
    /// <summary>Is Shift held down?</summary>
    public bool IsSneaking { get; init; }
    
    /// <summary>If <c>true</c>, the number of items in the stack will decrease by 1.</summary>
    public bool ConsumeItem { get; set; }
}