using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;

namespace VoxelSharp.API.Events;

public static class ModEvents
{
    public static event Action<BlockBrokenArgs>? BlockBroken;
    public static event Action<BlockPlacedArgs>? BlockPlaced;

    public static event Action? WorldTick; 
    
    
    internal static void InvokeBlockBroken(BlockBrokenArgs args) => BlockBroken?.Invoke(args);
    internal static void InvokeBlockPlaced(BlockPlacedArgs args) => BlockPlaced?.Invoke(args);
    internal static void InvokeWorldTick() => WorldTick?.Invoke();
}

public class BlockBrokenArgs
{
    public required BlockPos Position { get; init; }
    public required BlockDefinition Block { get; init; }
    public required Identifier BlockId { get; init; }
    public bool Cancel { get; set; } = false;
    public bool Handled { get; set; } = false;
}

public class BlockPlacedArgs
{
    public required BlockPos Position { get; init; }
    public required BlockDefinition Block { get; init; }
    public required Identifier BlockId { get; init; }
}
