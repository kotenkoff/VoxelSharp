using VoxelSharp.API.Core;

namespace VoxelSharp.API.Items;

public class ItemDefinition(Identifier name, Identifier texture)
{
    public Identifier Name { get; } = name;
    public Identifier Texture { get; } = texture;

    public int MaxStack { get; init; } = 64;
    public bool IsBlockItem { get; }

    public Identifier? PlacesBlock { get; init; }
    
    public bool IsHidden { get; init; } = false;
}