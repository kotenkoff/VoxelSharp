using VoxelSharp.API.Core;

namespace VoxelSharp.API.Blocks;

public class BlockDefinition(Identifier name, TexturesIds ids)
{
    public Identifier Name { get; } = name;
    public TexturesIds TexturesIds { get; } = ids;
    
    public string CreativeTab { get; init; } = "vanilla:blocks";
    public bool IsHidden { get; init; }
    
    
    public IBlockOnBroken? OnBroken { get; init; }
    public IBlockOnPlaced? OnPlaced { get; init; }
    public IBlockOnInteract? OnInteract { get; init; }
    
    
    public IBlockDataProvider? DataProvider { get; init; }
    public Identifier? DropsItem { get; init; }
}


public sealed record TexturesIds(Identifier Top, Identifier Bottom, Identifier Side)
{
    public static TexturesIds Uniform(Identifier all) => new(all, all, all);
    
    public static TexturesIds Sides(Identifier top, Identifier bottom, Identifier side)
    => new(top, bottom, side);
}