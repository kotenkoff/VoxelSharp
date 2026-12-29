# Предметы

Всё ниже перечисленное находится в пространстве имен `VoxelSharp.API.Items`.

## ItemDefinition

Класс определения предмета. В нём хранится информация о предмете, которая создается при регистрации предмета.

### Сигнатура
```csharp
public class ItemDefinition(Identifier name, Identifier texture)
{
    public Identifier Name { get; } = name;
    public Identifier Texture { get; } = texture;

    public int MaxStack { get; init; } = 64;

    public Identifier? PlacesBlock { get; init; }
    
    public bool IsHidden { get; init; } = false;
    
    public Identifier? ToolType { get; init; }
    public float MiningSpeed { get; init; } = 1f;
    public float Durability { get; init; } = 0f;
    
    public IItemOnUse? OnUse { get; init; }
    public IItemOnUseOnBlock? OnUseOnBlock { get; init; }
}
```

### Поля класса
- `Name` — Иденфикатор предмета. К примеру `"vanilla:wooden_sword"`.
- `Texture` — Иденфикатор текстуры предмета.
- `MaxStack` — Максимальное количество предметов в стаке. По умолчанию 64.
- `PlacesBlock` — Иденфикатор блока, который будет ставиться при использовании предмета.
- `IsHidden` — Прятать ли этот предмет в меню креатива? По умолчанию `false`.
- `ToolType` — Тип инструмента (можно выбрать ванильные типы из [VanillaToolsType] из пространства имен `VoxelSharp.API.Tools`).
- `MiningSpeed` — Скорость добычи предметом. По умолчанию 1 (как рука).
- `Durability` — Прочность. По умолчанию 0 (бесконечная прочность).
- `OnUse` — класс, реализующий интерфейс [IItemOnUse].
- `OnUseBlock` — класс, реализующий интерфейс [IItemOnUseBlock].
> [!Note]
> Все поля, которые помечены `?`, являются не обязательными и если они не заполнены, то не будут использоваться игрой.


