using VoxelSharp.API.Items;

namespace VoxelSharp.API.Recipes;

public class RecipeMatch(ItemStack result, int[] consumedIndices)
{
    public ItemStack Result { get; } = result;
    public int[] ConsumedIndices { get; } = consumedIndices;
}