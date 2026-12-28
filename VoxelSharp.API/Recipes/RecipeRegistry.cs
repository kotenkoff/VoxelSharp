namespace VoxelSharp.API.Recipes;

public static class RecipeRegistry
{
    private static readonly HashSet<IRecipe> Recipes = [];
    
    public static void Register(IRecipe recipe)
    {
        Recipes.Add(recipe);
    }

    public static RecipeMatch? FindMatch(CraftingGrid grid)
    {
        foreach (var recipe in Recipes)
        {
            var match = recipe.TryCraft(grid);
            if (match is not null)
                return match;
        }
        return null;
    }

    public static IEnumerable<IRecipe> GetAll()
    {
        throw new NotImplementedException();
    }
}