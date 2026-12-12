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
    public  BlockPos Position { get; }
    public BlockDefinition Block { get; }
    public ResourceLocation BlockId { get; }
    public bool Cancel { get; set; }
    public bool Handled { get; set; }
}

public class BlockPlacedArgs
{
    public  BlockPos Position { get; }
    public BlockDefinition Block { get; }
    public ResourceLocation BlockId { get; }
    public bool Cancel { get; set; }
    public bool Handled { get; set; }
}
