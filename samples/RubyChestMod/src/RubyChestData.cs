using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Items;
using VoxelSharp.API.World;

namespace RubyChestMod;

public class RubyChestData : IBlockData
{
    public Inventory Inventory = new(3);
    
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