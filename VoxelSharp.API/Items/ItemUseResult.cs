namespace VoxelSharp.API.Items;

public enum ItemUseResult
{
    /// <summary>The item did not process the use action; a block is placed.</summary>
    Pass,
    /// <summary>The item has been used, the action is complete (no need to place a block).</summary>
    Success,
    /// <summary>The attempt to use it failed, but nothing happens afterward.</summary>
    Fail
}