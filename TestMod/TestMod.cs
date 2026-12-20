using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Events;

namespace TestMod;

public class TestMod : IMod
{
    public static IModContext Context { get; private set; } = null!;
    
    public void OnLoad(IModContext context)
    {
        if (Context != null)
            throw new InvalidOperationException("TestMod already initialized!");
        Context = context;
        
        context.Logger.Info("Mod Loaded!");

        var def = new BlockDefinition(ResourceLocation.Parse("testmod:test_block"),
            TexturesIds.Uniform(ResourceLocation.Parse("testmod:textures/test_block.png")))
        {
            OnBroken = new TestBlockOnBroken()
        };
        
        BlockRegistry.Register(def);
        
        context.Logger.Info("Block registered!");

        ModEvents.BlockBroken += OnBlockBroken;
    }


    private void OnBlockBroken(BlockBrokenArgs blockBrokenArgs)
    {
        Context.Logger.Info(
            $"Block '{blockBrokenArgs.BlockId}' has broken at {blockBrokenArgs.Position.X},{blockBrokenArgs.Position.Y},{blockBrokenArgs.Position.Z}!");
    }
}

public class TestBlockOnBroken : IBlockOnBroken
{
    public void OnBroken(BlockPos pos)
    {
        TestMod.Context.Logger.Info($"Block {pos.X},{pos.Y},{pos.Z} has broken!");
    }
}

public class TestChestData : IBlockData
{
    public void Write(BinaryWriter writer)
    {
        throw new NotImplementedException();
    }

    public void Read(BinaryReader reader)
    {
        throw new NotImplementedException();
    }
}

public class TestChestDataProvider : IBlockDataProvider
{
    public IBlockData CreateNew()
    {
        return new TestChestData();
    }
}