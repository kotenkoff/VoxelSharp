using VoxelSharp.API.Core;
using VoxelSharp.API.Data;

namespace VoxelSharp.API.Blocks;

public class BlockDefinition(Identifier name, TexturesIds ids)
{
    // Основа
    public Identifier Name { get; } = name;
    public TexturesIds TexturesIds { get; } = ids;
    
    
    // Интерфейсы
    public IBlockOnBroken? OnBroken { get; init; }
    public IBlockOnPlaced? OnPlaced { get; init; }
    public IBlockOnInteract? OnInteract { get; init; }
    
    
    // Data
    public Identifier? DataId { get; init; }
    public IBlockContainer? Container { get; init; }
    
    
    // Предметы
    public Identifier? DropsItem { get; init; }


    // Инструменты
    public float Hardness { get; init; } = 1f;          // сколько секунд ломать рукой
    public Identifier? PreferredToolType { get; init; }     // быстрее с этим ToolType
    public float MinMiningSpeed { get; init; } = 0f;    //  нужно >= speed для дропа
}


public sealed record TexturesIds(Identifier Top, Identifier Bottom, Identifier Side)
{
    public static TexturesIds Uniform(Identifier all) => new(all, all, all);
    
    public static TexturesIds Sides(Identifier top, Identifier bottom, Identifier side)
        => new(top, bottom, side);
}