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
- `Name` — Идентификатор предмета. К примеру `"vanilla:wooden_sword"`.
- `Texture` — Идентификатор текстуры предмета.
- `MaxStack` — Максимальное количество предметов в стаке. По умолчанию 64.
- `PlacesBlock` — Идентификатор блока, который будет ставиться при использовании предмета.
- `IsHidden` — Прятать ли этот предмет в меню креатива? По умолчанию `false`.
- `ToolType` — Тип инструмента (можно выбрать ванильные типы из [VanillaToolsType] из пространства имен `VoxelSharp.API.Tools`).
- `MiningSpeed` — Скорость добычи предметом. По умолчанию 1 (как рука).
- `Durability` — Прочность. По умолчанию 0 (бесконечная прочность).
- `OnUse` — класс, реализующий интерфейс [IItemOnUse].
- `OnUseBlock` — класс, реализующий интерфейс [IItemOnUseBlock].
> [!Note]
> Все поля, которые помечены `?`, являются не обязательными и если они не заполнены, то не будут использоваться игрой.


## IItemOnUse

Интерфейс для [ItemDefinition](#itemdefinition), который вызывается при использовании игроком предмета (пока что в игре это ПКМ). Если поле `OnUseBlock` не заполнено, то `OnUse` вызывается, а если заполнено, то `OnUse` вызывается только если `OnUseBlock` не вызвался (это может произойти если игрок смотрит в небо или он не достает до блока).

### Сигнатура
```csharp
public interface IItemOnUse
{
    ItemUseResult OnUse(ItemUseArgs args);
}
```

### Параметры OnUse
- `args` — [Аргументы использования](#itemuseargs)

### Возвращаем значение
Возвращает [ItemUseResult](#itemuseresult).


## IItemOnUseBlock

Интерфейс для [ItemDefinition](#itemdefinition), который вызывается при использовании игроком предмета по блоку. Вызывается перед [IItemOnUse](#iitemonuse).

### Сигнатура
```csharp
public interface IItemOnUseOnBlock
{
    ItemUseResult OnUseOnBlock(ItemUseArgs args);
}
```

### Параметры OnUseOnBlock
- `args` — [Аргументы использования](#itemuseargs)

### Возвращаемое значение
Возвращает [ItemUseResult](#itemuseresult).


## ItemUseResult

Перечисление результата использования.

### Сигнатура
```csharp
public enum ItemUseResult
{
    Pass,
    Success,
    Fail
}
```

### Значения
- `Pass` — Предмет ничего не сделал. Блок ставится.
- `Success` — Предмет успешно совершил действие. Ничего не происходит (блок не ставится).
- `Fail` — Попытка использования провалилась, ничего дальше не происходит (блок не ставиться).


## ItemUseArgs

Класс аргументов использования предмета. 

### Сигнатура
```csharp
public class ItemUseArgs
{
    public required IWorldAccess World { get; init; }
    public BlockPos? TargetBlock { get; init; }
    public Vector3? TargetNormal { get; init; }
    public Identifier ItemId { get; init; }
    public ItemStack Stack { get; init; }
    public bool IsSneaking { get; init; }
    
    public bool ConsumeItem { get; set; }
}
```

### Поля класса
- `World` — Доступ к миру (см. [IWorldAccess])
- `TargetBlock` — Целевой блок. (`null` для [IItemOnUse](#iitemonuse) предмета).
- `TargetNormal` — Нормаль цели (`null` для [IItemOnUse](#iitemonuse) предмета).
- `ItemId` — Идентификатор предмета, который использовали
- `ItemStack` — [Стак предмета](#itemstack), который использовали
- `IsSneaking` — В присяде ли игрок?
- `ConsumeItem` — Уменьшить ли число предметов в стаке на 1?


## ItemStack

Структура для хранения стака предметов.

## Сигнатура
```csharp
public readonly record struct ItemStack(Identifier ItemId, int Count)
{
    public bool IsEmpty => Count <= 0;
}
```

### Поля класса
- `ItemId` — 