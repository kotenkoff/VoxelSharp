using VoxelSharp.API.Core;

namespace VoxelSharp.API.Items;

public class Inventory(int size)
{
    private ItemStack?[] _slots = new ItemStack?[size];
    public ItemStack? this[int index] => _slots[index];

    public int Size => _slots.Length;


    public void TryAdd(ItemStack stack, out ItemStack? leftover)
    {
        leftover = null;
        
        var def = ItemRegistry.GetDefinition(stack.ItemId);
        
        for (var i = 0; i < _slots.Length; i++)
        {
            var slot = _slots[i];
            if (slot is null) continue;
            if (slot.Value.ItemId != stack.ItemId) continue;
            
            if (slot.Value.Count >= def.MaxStack)  continue;
            
            int freeSpace = def.MaxStack - slot.Value.Count;
            var add = Math.Min(freeSpace, stack.Count);
            
            _slots[i] = new ItemStack(stack.ItemId, slot.Value.Count + add);
            stack = stack with { Count = stack.Count - add };
            if (stack.Count == 0) return;
        }

        for (int i = 0; i < _slots.Length; i++)
        {
            var slot = _slots[i];
            if (slot is not null) continue;
            
            var add = Math.Min(stack.Count, def.MaxStack);
            _slots[i] = new ItemStack(stack.ItemId, add);
            stack = stack with { Count = stack.Count - add };
            if (stack.Count == 0) return;
        }
        
        leftover = stack;
    }

    public void TryRemove(Identifier itemId, int count)
    {
        throw new NotImplementedException();
    }
}