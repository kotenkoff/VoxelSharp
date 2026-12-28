using VoxelSharp.API.Items;

namespace VoxelSharp.API.Recipes;

public class RecipeMatch
{
    public ItemStack Result { get; }
    public int[] ConsumedIndices { get; }
    
    public RecipeMatch(ItemStack result, int[] consumedIndices)
    {
        Result = result;
        ConsumedIndices = consumedIndices;
    }
}