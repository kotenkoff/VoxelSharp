using Serilog;
using VoxelSharp.API;
using VoxelSharp.API.Blocks;

namespace VoxelSharp.World;

public static class VanillaBlocks
{
    public static void RegisterAll()
    {
        try
        {
            BlockRegistry.RegisterSimple(Vanilla.BlockTest1, 
                ResourceLocation.Parse("vanilla:textures/block1.png"));
            BlockRegistry.RegisterSimple(Vanilla.BlockTest2,
                ResourceLocation.Parse("vanilla:textures/block2.png"));
        }
        catch (Exception e)
        {
            Log.Fatal(e, "Ошибка регистрации ванильных блоков");
            throw;
        }
    }
}