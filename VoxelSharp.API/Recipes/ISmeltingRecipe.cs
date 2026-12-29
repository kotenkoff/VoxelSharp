using VoxelSharp.API.Core;
using VoxelSharp.API.Items;

namespace VoxelSharp.API.Recipes;

public interface ISmeltingRecipe
{
    public bool TrySmelt(Identifier input, out ItemStack? result, out float? time);
}