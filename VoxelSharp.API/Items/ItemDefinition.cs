using VoxelSharp.API.Core;

namespace VoxelSharp.API.Items;

public class ItemDefinition(Identifier name, Identifier texture)
{
    public Identifier Name { get; } = name;
    public Identifier Texture { get; } = texture;

    public int MaxStack { get; init; } = 64;
    //public bool IsBlockItem { get; }

    public Identifier? PlacesBlock { get; init; }
    
    public bool IsHidden { get; init; } = false;
    
    public Identifier? ToolType { get; init; }
    public float MiningSpeed { get; init; } = 1f;   // скорость (1 = рука)
    public float Durability { get; init; } = 0f;    // прочность, 0 = бесконечный (пока)
    
    public IItemOnMine? OnMine { get; init; }
    public IItemOnBlockBroken? OnBlockBroken { get; init; }
    public IItemOnUse? OnUse { get; init; }
}