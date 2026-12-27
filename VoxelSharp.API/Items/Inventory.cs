using System.Collections;
using VoxelSharp.API.Core;
using VoxelSharp.API.Logging;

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

            if (slot.Value.Count >= def.MaxStack) continue;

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


    public void SetSlot(int slot, ItemStack? stack)
    {
        if (slot < 0 || slot >= _slots.Length) return;
        if (stack is null || stack.Value.Count <= 0)
        {
            _slots[slot] = null;
            return;
        }

        if (!ItemRegistry.TryGetDefinition(stack.Value.ItemId, out var def))
        {
            _slots[slot] = null;
            return;
        }
        
        if (stack.Value.Count > def.MaxStack)
        {
            ApiLog.Warning($"SetSlot: count {stack.Value.Count} > MaxStack {def.MaxStack} for {stack.Value.ItemId}, clamping");
            stack = stack.Value with { Count = def.MaxStack };
        }

        _slots[slot] = stack;
    }


    public void ConsumeOne(int slot)
    {
        if (slot < 0 || slot >= _slots.Length) return;

        var stack = _slots[slot];
        if (stack is null) return;
        _slots[slot] = stack.Value.Count > 1
            ? stack.Value with { Count = stack.Value.Count - 1 }
            : null;
    }

    public void AddOne(int slot, Identifier? itemId = null)
    {
        if (slot < 0 || slot >= _slots.Length) return;
        
        var stack = _slots[slot];
        if (stack is null && itemId is null) return;

        if (stack is not null)
        {
            SetSlot(slot, new ItemStack(stack.Value.ItemId, stack.Value.Count + 1));
        }
        else if (stack is null && itemId is not null)
        {
            SetSlot(slot, new ItemStack(itemId.Value, 1));
        }
    }


    public IEnumerable<(int index, ItemStack stack)> GetFilledSlots()
    {
        for (int i = 0; i < _slots.Length; i++)
            if (_slots[i] is { } stack)
                yield return (i, stack);
    }
}