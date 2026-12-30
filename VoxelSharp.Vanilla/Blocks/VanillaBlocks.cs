using VoxelSharp.API.Core;
using VoxelSharp.API.Helpers;

namespace VoxelSharp.Vanilla.Blocks;

internal static class VanillaBlocks
{
    public static readonly Identifier BlockTest1 = Identifier.Parse("vanilla:block_test1");
    public static readonly Identifier BlockTest2 = Identifier.Parse("vanilla:block_test2");
    public static readonly Identifier BlockDirty = Identifier.Parse("vanilla:block_dirty");
    public static readonly Identifier BlockSand = Identifier.Parse("vanilla:block_sand");
    public static readonly Identifier BlockSnow = Identifier.Parse("vanilla:block_snow");
    public static readonly Identifier BlockWood = Identifier.Parse("vanilla:block_wood");
    public static readonly Identifier BlockLeaves = Identifier.Parse("vanilla:block_leaves");
    
    public static void RegisterAll()
    {
        BlockItems.RegisterSimple(BlockTest1, "vanilla:textures/block_test1.png");
        BlockItems.RegisterSimple(BlockTest2, "vanilla:textures/block_test2.png");
        BlockItems.RegisterSimple(BlockSand, "vanilla:textures/block_sand.png");
        BlockItems.RegisterSimple(BlockSnow, "vanilla:textures/block_snow.png");
        BlockItems.RegisterSimple(BlockDirty, "vanilla:textures/block_dirty.png");
        BlockItems.RegisterSimple(BlockWood, "vanilla:textures/block_wood.png");
        BlockItems.RegisterSimple(BlockLeaves, "vanilla:textures/block_leaves.png");
    }
}