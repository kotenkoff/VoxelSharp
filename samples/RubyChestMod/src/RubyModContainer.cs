using VoxelSharp.API.Blocks;
using VoxelSharp.API.World;

namespace RubyChestMod;

public class RubyModContainer : IBlockContainer
{
    public Inventory GetInventory(IWorldAccess world, BlockPos pos)
    {
        if (world.TryGetBlockData(pos, out RubyModChestData data))
            return data.Inventory;
        
        throw new InvalidOperationException($"No ruby chest data at {pos}");
    }
}