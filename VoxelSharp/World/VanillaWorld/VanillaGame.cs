using Serilog;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Data;
using VoxelSharp.API.Helpers;
using VoxelSharp.API.Items;
using VoxelSharp.API.Recipes;
using VoxelSharp.API.Recipes.Vanilla;
using VoxelSharp.API.Tools;

namespace VoxelSharp.World.VanillaWorld;

public static class VanillaGame
{
    public static void RegisterAll()
    {
        try
        {
            BlockItems.RegisterSimple(VanillaBlocks.BlockTest1, "vanilla:textures/block1.png");
            BlockItems.RegisterSimple(VanillaBlocks.BlockTest2, "vanilla:textures/block2.png");
            BlockItems.RegisterSimple(VanillaBlocks.BlockDirty, "vanilla:textures/dirty.png");
            BlockItems.RegisterSimple(VanillaBlocks.BlockSand, "vanilla:textures/sand.png");
            BlockItems.RegisterSimple(VanillaBlocks.BlockSnow, "vanilla:textures/snow.png");
            BlockItems.RegisterSimple(VanillaBlocks.BlockLeaves, "vanilla:textures/leaves.png");
            
            BlockItems.RegisterSimpleWithBlockDef(new BlockDefinition(VanillaBlocks.BlockWood,
                TexturesIds.Uniform(Identifier.Parse("vanilla:textures/wood.png")))
            {
                DropsItem = VanillaBlocks.BlockWood,
                Hardness = 1.5f,
                PreferredToolType = VanillaTools.ToolAxe
            }, "vanilla:textures/wood.png");
            
           BlockRegistry.Register(new BlockDefinition(VanillaBlocks.BlockChest,
               TexturesIds.Uniform(Identifier.Parse("vanilla:textures/chest.png")))
           {
               DropsItem = VanillaBlocks.BlockChest,
               DataId = Identifier.Parse("vanilla:chest_data"),
               Container = new VanillaChestContainer()
           });
           ItemRegistry.Register(new ItemDefinition(VanillaBlocks.BlockChest, Identifier.Parse("vanilla:textures/chest.png"))
           {
               PlacesBlock = VanillaBlocks.BlockChest,
           });
           DataRegistry.Register(Identifier.Parse("vanilla:chest_data"), () => new VanillaChestData());

           BlockRegistry.Register(new BlockDefinition(VanillaBlocks.BlockFurnace,
               TexturesIds.Uniform(Identifier.Parse("vanilla:textures/furnace.png")))
           {
               DropsItem = VanillaBlocks.BlockFurnace,
               DataId = Identifier.Parse("vanilla:furnace_data"),
               Container = new VanillaFurnaceContainer()
           });
           ItemRegistry.Register(new ItemDefinition(VanillaBlocks.BlockFurnace, Identifier.Parse("vanilla:textures/furnace.png"))
           {
               PlacesBlock = VanillaBlocks.BlockFurnace
           });
           DataRegistry.Register(Identifier.Parse("vanilla:furnace_data"), () => new VanillaFurnaceData());

           
           
           #region Tools

           ItemRegistry.Register(new ItemDefinition(Identifier.Parse("vanilla:wooden_axe"),
               Identifier.Parse("vanilla:textures/axe.png"))
           {
               MaxStack = 1,
               ToolType = VanillaTools.ToolAxe
           });

           #endregion

           #region Recipes

           RecipeRegistry.Register(new ShapedRecipe(
               key: new Dictionary<char, Identifier> { ['S'] = VanillaBlocks.BlockTest2 },
               pattern: ["SSS"],
               result: new ItemStack(VanillaBlocks.BlockDirty, 1)));

           #endregion
        }
        catch (Exception e)
        {
            Log.Fatal(e, "Ошибка регистрации ванильных блоков");
            throw;
        }
    }
}