using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;

namespace TestMod;

public class TestMod : IMod
{
    public void OnLoad(IModContext context)
    {
        context.Logger.Info("Mod Loaded!");
        
        BlockRegistry.RegisterSimple(ResourceLocation.Parse("testmod:test_block"),
            ResourceLocation.Parse("testmod:textures/test_block.png"));
        
        context.Logger.Info("Block registered!");
    }
}