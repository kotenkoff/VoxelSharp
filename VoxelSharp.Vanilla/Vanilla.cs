using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.World;
using VoxelSharp.Vanilla.Blocks;
using VoxelSharp.Vanilla.World;

namespace VoxelSharp.Vanilla;

public class Vanilla : IMod
{
    public static IModContext Context { get; private set; } = null!;

    public void OnLoad(IModContext context)
    {
        if (Context != null)
            throw new Exception("The context is already loaded");
        Context = context;
        Context.Logger.Info("Loading Vanilla...");
        
        
        VanillaBlocks.RegisterAll();
        Context.Logger.Info($"After RegisterAll: " +
                            $"Test1={BlockRegistry.TryGetId(VanillaBlocks.BlockTest1, out _)} " +
                            $"Test2={BlockRegistry.TryGetId(VanillaBlocks.BlockTest2, out _)} " +
                            $"Air={BlockRegistry.BlockAirId}");
        
        Context.Logger.Info($"API Location: {typeof(WorldGeneration).Assembly.Location}");        
        WorldGeneration.RegisterTerrainGenerator(new VanillaTerrainGenerator());
    }
}