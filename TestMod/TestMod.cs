using VoxelSharp.API.Core;

namespace TestMod;

public class TestMod : IMod, IModReady
{
    public void OnLoad(IModContext context)
    {
        context.Logger.Info("Mod Loaded!");
    }
    
    public void OnReady(IModContext context)
    {
        context.Logger.Info("Mod Ready!");
    }
}