using VoxelSharp.API.Core;
using VoxelSharp.API.Items;

namespace VoxelSharp.API.Recipes.Vanilla;

public class SmeltingRecipe(Identifier input, ItemStack result, float time) : ISmeltingRecipe
{
    public Identifier Input { get; } = input;
    public ItemStack Result { get; } = result;
    public float Time { get; } = time;


    public bool TrySmelt(Identifier input, out ItemStack? result, out float? time)
    {
        if (input == Input)
        {
            result = Result;
            time = Time;
            return true;
        }

        time = null;
        result = null;
        return false;
    }
}