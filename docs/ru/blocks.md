# Блоки

## BlockDefinition
Класс определения блока. В нем хранится информация о блоке, которая создается при регистрации блока.

### Сигнатура
```csharp
public class BlockDefinition(Identifier name, TexturesIds ids)
{
    public Identifier Name { get; } = name;
    public TexturesIds TexturesIds { get; } = ids;
    
    
    public IBlockOnBroken? OnBroken { get; init; }
    public IBlockOnPlaced? OnPlaced { get; init; }
    public IBlockOnInteract? OnInteract { get; init; }
    
    
    public Identifier? DataId { get; init; }
    public IBlockContainer? Container { get; init; }
    
    
    public Identifier? DropsItem { get; init; }


    public float Hardness { get; init; } = 1f;
    public Identifier? PreferredToolType { get; init; }
    public float MinMiningSpeed { get; init; } = 0f;
}
```

### Поля класса
- `Name` — Идентификатор блока (имя). К примеру `"vanilla:stone"`.
- `TextureIds` — Имена текстур для сторон блока (см. [TextureIds](#textureids)).
- `OnBroken` — Класс, реализующий интерфейс `IBlockOnBroken` (см. [IBlockOnBroken]).
- `OnPlaced` - Класс, реализующий интерфейс `IBlockOnPlaced` (см. [IBlockOnPlace]).
- `IBlockOnInteract` — Класс, реализующий интерфейс `IBlockOnInteract` (см. [IBlockOnInteract]).
- `DataId` — Идентификатор данных блока из `DataRegistry` (см. [DataRegistry]).
- `Container` — Класс, реализующий интерфейс `IBlockContainer` (см. [IBlockContainer]).
- `DropsItem` — Идентификатор предмета, который падает при ломании блока (если его сломали инструментом с подходящей скоростью добычи).
- `Hardness` — Твердость блока (влияет на скорость добычи).
- `PreferredTool` — Идентификатор предпочтительного типа инструмента (см. [ItemDefinition]). Если блок добывается не подходящим инструментом, то скорость добычи падает до 70%.
- `MinMiningSpeed` — Минимальная скорость добычи инструмента, чтобы блок дропнул предмет при добыче (см. [ItemDefinition]). Если меньше, то ничего не дропнется.

> [!Note]
> Все поля, которые помечены `?`, являются не обязательными и если они не заполнены, то не будут использоваться игрой. 

### Пример: каменный блок
```csharp
BlockRegistry.Register(new BlockDefinition(Identifier.Parse("vanilla:stone"),
    TexturesIds.Uniform(Identifier.Parse("vanilla:textures/stone.png"))) 
{
    DropsItem = Identifier.Parse("vanilla:stone"),   // блок дропает себя (если зарегистрирован предмет)
    PreferredToolType = VanillaTools.ToolPickaxe     // Предподчительнее будет добывать какой-нибудь киркой
});
```
Смотрите также [TextureIds](#textureids) и [Правила Identifier](general-info.md#правила-identifier).


## TextureIds
Класс, который хранит идентификаторы текстур для сторон блока (также см. [Правила Identifier](general-info.md#правила-identifier)).

### Сигнатура
```csharp
public sealed record TexturesIds(Identifier Top, Identifier Bottom, Identifier Side)
{
    public static TexturesIds Uniform(Identifier all) => new(all, all, all);
    
    public static TexturesIds Sides(Identifier top, Identifier bottom, Identifier side)
    => new(top, bottom, side);
}
```

### Поля класса
- `Top` — Идентификатор текстуры верхней грани.
- `Bottom` — Идентификатор текстуры нижней грани.
- `Side` — Идентификатор текстуры боковых граней.