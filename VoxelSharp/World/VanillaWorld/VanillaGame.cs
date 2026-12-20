using Serilog;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Items;

namespace VoxelSharp.World.VanillaWorld;

public static class VanillaGame
{
    public static void RegisterAll()
    {
        try
        {
            BlockRegistry.RegisterSimple(Vanilla.BlockTest1, 
                Identifier.Parse("vanilla:textures/block1.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockTest2,
                Identifier.Parse("vanilla:textures/block2.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockDirty,
                Identifier.Parse("vanilla:textures/dirty.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockSand,
                Identifier.Parse("vanilla:textures/sand.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockSnow,
                Identifier.Parse("vanilla:textures/snow.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockWood,
                Identifier.Parse("vanilla:textures/wood.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockLeaves,
                Identifier.Parse("vanilla:textures/leaves.png"));

            BlockRegistry.Register(new BlockDefinition(Vanilla.BlockChest,
                TexturesIds.Uniform(Identifier.Parse("vanilla:textures/chest.png")))
            {
                DropsItem = Vanilla.BlockChest
            });
            ItemRegistry.Register(new ItemDefinition(Vanilla.BlockChest,
                Identifier.Parse("vanilla:textures/chest.png")));
        }
        catch (Exception e)
        {
            Log.Fatal(e, "Ошибка регистрации ванильных блоков");
            throw;
        }
    }
}