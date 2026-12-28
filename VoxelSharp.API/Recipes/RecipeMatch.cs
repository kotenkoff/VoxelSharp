using VoxelSharp.API.Items;

namespace VoxelSharp.API.Recipes;

public class RecipeMatch
{
    public required ItemStack Result { get; init; }
    public required int[] ConsumedCounts { get; init; }
}