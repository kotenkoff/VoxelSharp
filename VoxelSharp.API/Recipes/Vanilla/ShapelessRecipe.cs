using VoxelSharp.API.Core;
using VoxelSharp.API.Items;

namespace VoxelSharp.API.Recipes.Vanilla;

public class ShapelessRecipe(ItemStack result, Dictionary<Identifier, int> ingredients) : IRecipe
{
    public ItemStack Result { get; } = result;

    public RecipeMatch? TryCraft(CraftingGrid grid)
    {
        var consumed = new List<int>();
        
        foreach (var idx in grid.GetFilledIndices())
        {
            var itemId = grid[idx]!.Value.ItemId;
            var itemCount = grid[idx]!.Value.Count;
            
            if (!ingredients.TryGetValue(itemId, out var count) || itemCount < count)
                return null;
            
            consumed.Add(idx);
        }
        
        
        return new RecipeMatch(Result, [.. consumed]);
    }
}