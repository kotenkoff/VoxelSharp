using VoxelSharp.API.Items;

namespace VoxelSharp.API.Recipes;

public class CraftingGrid(int width, int height)
{
    public int Width { get; } = width;
    public int Height { get; } = height;
    public int Size => Width * Height;
    
    private readonly ItemStack?[] _slots = new ItemStack?[width * height];

    public ItemStack? this[int x, int y]
    {
        get => this[y * Width + x];
        set => this[y * Width + x] = value;
    }

    public ItemStack? this[int index]
    {
        get => _slots[index];
        set => _slots[index] = value;
    }

    public void Clear() => Array.Clear(_slots);
    
    public void ConsumeSlots(int[] indices)
    {
        foreach (var idx in indices)
        {
            var stack = _slots[idx];
            if (stack is null) continue;
            _slots[idx] = stack.Value.Count > 1 
                ? stack.Value with { Count = stack.Value.Count - 1 } 
                : null;
        }
    }
    
    public int[] GetFilledIndices()
    {
        var list = new List<int>();
        for (int i = 0; i < _slots.Length; i++)
            if (_slots[i] is not null) list.Add(i);
        return list.ToArray();
    }
}