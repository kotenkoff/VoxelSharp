using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.World;

namespace TestMod;

public class TestMod : IMod
{
    public static IModContext Context { get; private set; } = null!;
    
    public void OnLoad(IModContext context)
    {
        if (Context != null)
            throw new InvalidOperationException("TestMod already initialized!");
        Context = context;
        
        var def = new BlockDefinition(ResourceLocation.Parse("testmod:test_chest"),
            TexturesIds.Uniform(ResourceLocation.Parse("testmod:textures/test_block.png")))
        {
            DataProvider =  new TestChestDataProvider(),
            OnInteract = new TestChessOnInteract()
        };
        
        BlockRegistry.Register(def);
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

public class TestChessOnInteract : IBlockOnInteract
{
    public void OnInteract(IWorldAccess world, BlockPos pos)
    {
        world.SetBlock(pos.Add(0, 1, 0), Vanilla.BlockSnow);
    }
}