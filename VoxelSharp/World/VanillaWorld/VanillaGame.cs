using Serilog;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Data;
using VoxelSharp.API.Helpers;
using VoxelSharp.API.Items;

namespace VoxelSharp.World.VanillaWorld;

public static class VanillaGame
{
    public static void RegisterAll()
    {
        try
        {
            BlockItems.RegisterSimple(Vanilla.BlockTest1, "vanilla:textures/block1.png");
            BlockItems.RegisterSimple(Vanilla.BlockTest2, "vanilla:textures/block2.png");
            BlockItems.RegisterSimple(Vanilla.BlockDirty, "vanilla:textures/dirty.png");
            BlockItems.RegisterSimple(Vanilla.BlockSand, "vanilla:textures/sand.png");
            BlockItems.RegisterSimple(Vanilla.BlockSnow, "vanilla:textures/snow.png");
            BlockItems.RegisterSimple(Vanilla.BlockWood, "vanilla:textures/wood.png");
            BlockItems.RegisterSimple(Vanilla.BlockLeaves, "vanilla:textures/leaves.png");
            
           BlockRegistry.Register(new BlockDefinition(Vanilla.BlockChest,
               TexturesIds.Uniform(Identifier.Parse("vanilla:textures/chest.png")))
           {
               DropsItem = Vanilla.BlockChest,
               DataId = Identifier.Parse("vanilla:chest_data"),
               Container = new VanillaChestContainer()
           });
           ItemRegistry.Register(new ItemDefinition(Vanilla.BlockChest, Identifier.Parse("vanilla:textures/chest.png"))
           {
               PlacesBlock = Vanilla.BlockChest,
           });
           DataRegistry.Register(Identifier.Parse("vanilla:chest_data"), () => new VanillaChestData());

           BlockRegistry.Register(new BlockDefinition(Vanilla.BlockFurnace,
               TexturesIds.Uniform(Identifier.Parse("vanilla:textures/furnace.png")))
           {
               DropsItem = Vanilla.BlockFurnace,
               DataId = Identifier.Parse("vanilla:furnace_data"),
               Container = new VanillaFurnaceContainer()
           });
           ItemRegistry.Register(new ItemDefinition(Vanilla.BlockFurnace, Identifier.Parse("vanilla:textures/furnace.png"))
           {
               PlacesBlock = Vanilla.BlockFurnace
           });
           DataRegistry.Register(Identifier.Parse("vanilla:furnace_data"), () => new VanillaFurnaceData());
        }
        catch (Exception e)
        {
            Log.Fatal(e, "Ошибка регистрации ванильных блоков");
            throw;
        }
    }
}