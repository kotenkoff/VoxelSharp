using Serilog;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Items;
using VoxelSharp.API.World;

namespace VoxelSharp.World.VanillaWorld;

public class VanillaChestData : IBlockData
{
    public Inventory Inventory = new(5);
    
    public void Write(BinaryWriter writer)
    {
        var filledSlots = Inventory.FilledSlots().ToArray();
        writer.Write(filledSlots.Length);
        foreach (var (index, stack) in filledSlots)
        {
            writer.Write(index);
            writer.Write(stack.ItemId.ToString());
            writer.Write(stack.Count);
        }
    }

    public void Read(BinaryReader reader)
    {
        var filledSlotCount = reader.ReadInt32();
        for (int i = 0; i < filledSlotCount; i++)
        {
            var index = reader.ReadInt32();
            var id = reader.ReadString();
            var count = reader.ReadInt32();
            Inventory.SetSlot(index, new ItemStack(Identifier.Parse(id), count));
        }
    }
}

public class VanillaChestContainer : IBlockContainer
{
    public Inventory GetInventory(IWorldAccess world, BlockPos pos)
    {
        if (world.TryGetBlockData(pos, out VanillaChestData data))
            return data.Inventory;
        
        throw new InvalidOperationException($"No chest data at {pos}");
    }
}

public class VanillaChestOnInteract : IBlockOnInteract
{
    public void OnInteract(IWorldAccess world, BlockPos pos)
    {
    }
}