# Данные блока

> [!NOTE]
> Всё ниже перечисленное находиться в пространстве имен `VoxelSharp.API.Data`.

## IBlockData

Интерфейс для хранения данных блока.

### Сигнатура
```csharp
public interface IBlockData
{
    public void Write(BinaryWriter writer);
    public void Read(BinaryReader reader);
}
```

### Методы класса
- `Write` — Метод для сохранения данных блока. Вызывается при сохранении чанка. Принимает `BinaryWriter` для записи данных.
- `Read` — Метод для загрузки данных блока. Вызывается при загрузке чанка. Принимает `BinaryReader` для чтения данных.


## ITickingBlockData

Интерфейс для [IBlockData](#iblockdata), который тикает каждый тик мира.

### Сигнатура
```csharp
public interface ITickingBlockData : IBlockData
{
    bool OnTick(IWorldAccess world, BlockPos pos, float dt);
}
```

### Параметры OnTick
- `world` — доступ к миру (см. [IWorldAccess])
- `pos` — позиция блока (мировые координаты)
- `dt` — фиксированный шаг тика

### Возвращаемое значение
- `true` — Когда надо продолжать работать
-  `false` — Когда работа завершена и не надо ничего делать

> [!IMPORTANT]
> `OnTick` вызывается **только** для активных блоков. Если метод вернул `false`, то блок считается как не активный.
> Активировать блок надо вручную (к примеру через [IBlockOnInteract](blocks.md#iblockoninteract)), если для него не используется ванильный UI.


## DataRegistry

Регистр всех [IBlockData](#iblockdata) в игре.

### Сигнатура
```csharp
public static class DataRegistry
{
    public static void Register(Identifier dataId, Func<IBlockData> factory);
    
    public static bool TryCreate(Identifier dataId, out IBlockData data);
}
```

### Методы класса
- `Register` — Регистрирует фабрику для создания [IBlockData](#iblockdata) и индефикатор. Бросает `DataRegistryException`, если [IBlockData](#iblockdata) под таким индефикатором уже зарегистрирован.
- `TryCreate` —  Возвращает `true`, если удалось создать экземпляр данных блока и кладет его в `out` переменную `data`, а `false`, если не удалось.


## IBlockContainer

Интерфейс для блоков, которые представляют собой контейтер.

### Сигнатура
```csharp
public interface IBlockContainer
{
    Inventory GetInventory(IWorldAccess world, BlockPos pos);
}
```

### Параметры GetInventory
- `world` — доступ к миру (см. [IWorldAccess])
- `pos` — позиция блока (мировые координаты)

### Возвращаемое значение
Метод должен возвращать [Inventory] из [IBlockData], чтобы игра смогла нарисовать UI.

### Пример
```csharp
public class VanillaChestContainer : IBlockContainer
{
    public Inventory GetInventory(IWorldAccess world, BlockPos pos)
    {
        if (world.TryGetBlockData(pos, out VanillaChestData data))
            return data.Inventory;
        
        throw new InvalidOperationException($"No chest data at {pos}");
    }
}
```