using VoxelSharp.API.Core;
using VoxelSharp.API.UI;
using VoxelSharp.API.World;
using VoxelSharp.Vanilla.Blocks;
using VoxelSharp.Vanilla.UI;
using VoxelSharp.Vanilla.World;

namespace VoxelSharp.Vanilla;

public class Vanilla : IMod
{
    public static IModContext Context { get; private set; } = null!;

    public void OnLoad(IModContext context)
    {
        if (Context is not null)
            throw new Exception("The context is already loaded");
        Context = context;
        Context.Logger.Info("Loading Vanilla...");
        
        
        VanillaBlocks.RegisterAll();
            
        WorldGeneration.RegisterTerrainGenerator(new VanillaTerrainGenerator());
        
        HudRegistry.Register(new HealthHud());
    }
}