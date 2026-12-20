using VoxelSharp.API.Core;

namespace VoxelSharp.API.Blocks;

public class BlockDefinition(ResourceLocation name, TexturesIds ids)
{
    public ResourceLocation Name { get; } = name;
    public TexturesIds TexturesIds { get; } = ids;
    
    public string CreativeTab { get; init; } = "vanilla:blocks";
    public bool IsHidden { get; init; } = false;
    
    
    public IBlockOnBroken? OnBroken { get; init; } = null;
    public IBlockOnPlaced? OnPlaced { get; init; } = null;
    public IBlockOnInteract? OnInteract { get; init; } = null;
    
    
    public IBlockDataProvider? DataProvider { get; init; } = null;
}


public sealed record TexturesIds(ResourceLocation Top, ResourceLocation Bottom, ResourceLocation Side)
{
    public static TexturesIds Uniform(ResourceLocation all) => new(all, all, all);
    
    public static TexturesIds Sides(ResourceLocation top, ResourceLocation bottom, ResourceLocation side)
    => new(top, bottom, side);
}