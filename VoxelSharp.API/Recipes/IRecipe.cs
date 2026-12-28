namespace VoxelSharp.API.Recipes;

public interface IRecipe
{
    RecipeMatch? TryCraft(CraftingGrid grid);
}