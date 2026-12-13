using Serilog;
using VoxelSharp.API;
using VoxelSharp.API.Blocks;

namespace VoxelSharp.World;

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
        }
        catch (Exception e)
        {
            Log.Fatal(e, "Ошибка регистрации ванильных блоков");
            throw;
        }
    }
}