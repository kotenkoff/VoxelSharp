using VoxelSharp.API.Core;

namespace TestMod;

public class TestMod : IMod
{
    public void OnLoad(IModContext context)
    {
        context.Logger.Info("Hello World!");
    }
}