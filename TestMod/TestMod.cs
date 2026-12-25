using VoxelSharp.API.Core;
using VoxelSharp.API.Helpers;

namespace TestMod;

public class TestMod : IMod
{
    public static IModContext Context { get; private set; } = null!;
    
    public void OnLoad(IModContext context)
    {
        if (Context != null)
            throw new InvalidOperationException("TestMod already initialized!");
        Context = context;
        
        BlockItems.RegisterSimple("testmod:test_block", "testmod:textures/test_block.png");
    }
}