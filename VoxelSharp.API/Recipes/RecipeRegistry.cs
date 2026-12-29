using VoxelSharp.API.Core;
using VoxelSharp.API.Items;

namespace VoxelSharp.API.Recipes;

public static class RecipeRegistry
{
    private static readonly HashSet<IRecipe> Recipes = [];
    private static readonly HashSet<ISmeltingRecipe> SmeltingRecipes = [];
    
    public static void Register(IRecipe recipe)
    {
        Recipes.Add(recipe);
    }

    public static void Register(ISmeltingRecipe smeltingRecipe)
    {
        SmeltingRecipes.Add(smeltingRecipe);
    }
    

    public static RecipeMatch? FindMatch(CraftingGrid grid)
    {
        foreach (var recipe in Recipes)
        {
            var match = recipe.TryCraft(grid);
            if (match is not null) return match;
        }
        return null;
    }

    public static bool TryGetSmelting(Identifier input, out ItemStack? result, out float? time)
    {
        foreach (var recipe in SmeltingRecipes)
            if (recipe.TrySmelt(input, out result, out time)) return true;
        
        time = null;
        result = null;
        return false;
    }
    
    public static IEnumerable<IRecipe> GetAllRecipes() => Recipes;
    public static IEnumerable<ISmeltingRecipe> GetAllSmelting() => SmeltingRecipes;
}