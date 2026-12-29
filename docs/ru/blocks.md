# Блоки

> [!NOTE]
> Всё ниже перечисленное находится в пространстве имен `VoxelSharp.API.Blocks`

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
- `TexturesIds` — Экземпляр класса [TextureIds](#texturesids).
- `OnBroken` — Класс, реализующий интерфейс [IBlockOnBroken](#iblockonbroken).
- `OnPlaced` - Класс, реализующий интерфейс [IBlockOnPlaced](#iblockonplaced).
- `OnInteract` — Класс, реализующий интерфейс [IBlockOnInteract](#iblockoninteract).
- `DataId` — Идентификатор данных блока из [DataRegistry](block-data.md#dataregistry).
- `Container` — Класс, реализующий интерфейс [IBlockContainer](block-data.md#iblockcontainer).
- `DropsItem` — Идентификатор предмета, который падает при ломании блока (если его сломали инструментом с подходящей скоростью добычи).
- `Hardness` — Твердость блока (влияет на скорость добычи).
- `PreferredToolType` — Идентификатор предпочтительного типа инструмента (см. [ItemDefinition](items.md#itemdefinition)). Если блок добывается не подходящим инструментом, то скорость добычи падает до 30%.
- `MinMiningSpeed` — Минимальная скорость добычи инструмента, чтобы блок дропнул предмет при добыче (см. [ItemDefinition](items.md#itemdefinition)). Если меньше, то ничего не дропнется.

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
Смотрите также [TextureIds](#texturesids) и [Правила Identifier](general-info.md#правила-identifier).


## TexturesIds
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

### Методы класса

- `Uniform` возвращает новый `TexturesIds` с одининаковой текстурой на всех сторонах.
- `Sides` возвращает новый `TexturesIds` со своей текстурой для каждой стороны.

### Поля класса
- `Top` — Идентификатор текстуры верхней грани.
- `Bottom` — Идентификатор текстуры нижней грани.
- `Side` — Идентификатор текстуры боковых граней.


## IBlockOnBroken
Интерфейс для [BlockDefinition](#blockdefinition), который вызывается когда блок сломан.

### Сигнатура
```csharp
public interface IBlockOnBroken
{
    public void OnBroken(BlockPos pos);
}
```

### Параметры OnBroken
- `pos` — позиция блока в мире (мировые координаты)


## IBlockOnPlaced
Интерфейс для [BlockDefinition](#blockdefinition), который вызывается когда блок поставлен.

### Сигнатура
```csharp
public interface IBlockOnPlaced
{
    public void OnPlaced(BlockPos pos);
}
```

### Параметры OnPlaced
- `pos` — позиция блока в мире (мировые координаты)

## IBlockOnInteract
Интерфейс для [BlockDefinition](#blockdefinition), который вызывается когда с блоком провзаимодействовал игрок (пока только нажал ПКМ по блоку).

### Сигнатура
```csharp
public interface IBlockOnInteract
{
    void OnInteract(IWorldAccess world, BlockPos pos);
}
```

### Параметры OnInteract
- `world` — доступ к миру (см. [IWorldAccess])
- `pos` — позиция блока в мире (мировые координаты)


## BlockRegistry
Регистр всех блоков в игре.

### Сигнатура
```csharp
public static class BlockRegistry
{
    public static void Register(BlockDefinition blockDef);
    public static void RegisterSimple(Identifier name, Identifier allTexture);

    public static BlockDefinition GetDefinition(Identifier rl);
    public static bool TryGetBlockDefinition(Identifier loc, out BlockDefinition? blockDef);

    public static bool IsRegistered(Identifier loc);

    public static IEnumerable<BlockDefinition> GetAll();
}
```

### Методы класса
- `Register` — Регистрирует [BlockDefinition](#blockdefinition) в игре. Бросает `BlockRegistryException` если такой блок уже зарегистрирован.
- `RegisterSimple` — Сама создает [BlockDefinition](#blockdefinition) с указанным идентификатором и текстурой и регистрирует.
- `GetDefinition` — Возвращает [BlockDefinition](#blockdefinition) зарегистрированного блока с указанным идентификатором. Бросает `BlockRegistryException` если указанный не зарегистрирован.
- `TryGetBlockDefinition` — Возвращает `true`, если указанный блок зарегистрирован и кладет результат в `out` параметр `blockDef`, а `false`, если не зарегистрирован.
- `IsRegistered` — Возвращает `true`, если указанный блок зарегистрирован, а `false`, если не зарегистрирован.
- `GetAll` — Возвращает `IEnumarable<BlockDefinition>` всех зарегистрированных в регистре блоков.

## VanillaBlocks
Статический класс, в котором находятся индефикаторы всех ванильных блоков в игре.