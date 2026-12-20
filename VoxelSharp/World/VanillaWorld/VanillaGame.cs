using Serilog;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;

using ResLoc = VoxelSharp.API.Core.ResourceLocation;

namespace VoxelSharp.World.VanillaWorld;

public static class VanillaGame
{
    public static void RegisterAll()
    {
        try
        {
            BlockRegistry.RegisterSimple(Vanilla.BlockTest1, 
                ResourceLocation.Parse("vanilla:textures/block1.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockTest2,
                ResourceLocation.Parse("vanilla:textures/block2.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockDirty,
                ResourceLocation.Parse("vanilla:textures/dirty.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockSand,
                ResourceLocation.Parse("vanilla:textures/sand.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockSnow,
                ResourceLocation.Parse("vanilla:textures/snow.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockWood,
                ResourceLocation.Parse("vanilla:textures/wood.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockLeaves,
                ResourceLocation.Parse("vanilla:textures/leaves.png"));

            var chestDef = new BlockDefinition(Vanilla.BlockChest,
                TexturesIds.Uniform(ResLoc.Parse("vanilla:textures/chest.png")))
            {
                DataProvider =  new ChestDataProvider(),
                OnInteract = new ChestOnInteract()
            };
            BlockRegistry.Register(chestDef);
        }
        catch (Exception e)
        {
            Log.Fatal(e, "Ошибка регистрации ванильных блоков");
            throw;
        }
    }
}