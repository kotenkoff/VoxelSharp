using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;

namespace TestMod;

public class TestMod : IMod
{
    public void OnLoad(IModContext context)
    {
        Utils.ModContext = context;
        
        context.Logger.Info("Mod Loaded!");

        var def = new BlockDefinition(ResourceLocation.Parse("testmod:test_block"),
            TexturesIds.Uniform(ResourceLocation.Parse("testmod:textures/test_block.png")))
        {
            OnBroken = new TestBlockOnBroken()
        };
        
        BlockRegistry.Register(def);
        
        context.Logger.Info("Block registered!");
    }
}

public class TestBlockOnBroken : IBlockOnBroken
{
    public void OnBroken(BlockPos pos)
    {
        Utils.ModContext?.Logger.Info($"Block {pos.X},{pos.Y},{pos.Z} has broken!");
    }
}

public static class Utils
{
    public static IModContext? ModContext { get; set; }
}