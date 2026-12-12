using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;

namespace VoxelSharp.API.Events;

public static class ModEvents
{
    public static event Action<BlockBrokenArgs>? BlockBroken;
    public static event Action<BlockPlacedArgs>? BlockPlaced;

    internal static void InvokeBlockBroken(BlockBrokenArgs args) => BlockBroken?.Invoke(args);
    internal static void InvokeBlockPlaced(BlockPlacedArgs args) => BlockPlaced?.Invoke(args);
}

public class BlockBrokenArgs
{
    public required BlockPos Position { get; init; }
    public required BlockDefinition Block { get; init; }
    public required ResourceLocation BlockId { get; init; }
    public bool Cancel { get; set; }
    public bool Handled { get; set; }
}

public class BlockPlacedArgs
{
    public required BlockPos Position { get; init; }
    public required BlockDefinition Block { get; init; }
    public required ResourceLocation BlockId { get; init; }
    public bool Cancel { get; set; }
    public bool Handled { get; set; }
}
