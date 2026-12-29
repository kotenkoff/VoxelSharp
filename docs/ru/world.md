# Мир

> [!NOTE]
> Всё ниже перечисленное находится в пространстве имен `VoxelSharp.API.World`.

## IWorldAccess

Интерфейс для работы с миром. Его реализует игра.

### Сигнатура
```csharp
public interface IWorldAccess
{
    public Identifier GetBlock(BlockPos pos);
    public BlockDefinition? GetBlockDefinition(BlockPos pos);
    public void SetBlock(BlockPos pos, Identifier block);

    public bool TryGetBlockData<T>(BlockPos pos, out T data) where T : class, IBlockData;
    public void SetBlockData(BlockPos pos, IBlockData data);
    public void RemoveBlockData(BlockPos pos);
    
    public void ActivateBlock(BlockPos pos);
    public void DeactivateBlock(BlockPos pos);
}
```

### Методы интерфейса
- `GetBlock` — Возвращает идентификатор блока по указанной позиции. Если блок по позиции не зарегистрирован, то будет возвращен `Vanilla.BlockAir`.
- `GetBlockDefinition` — Возвращает [BlockDefinition] блока по указанной позиции. Если вернул `null`, то на позиции находится не зарегистрированный блок.
- `SetBlock` — Ставит указанный блок по указанной позиции.
- `TryGetBlockData` — Возвращает `true`, если удалось получить [IBlockData](block-data.md#iblockdata) по указанной позиции и кладет результат в `out` параметр `data`, а `false`, если не удалось.
- `SetBlockData` — Ставит [IBlockData](block-data.md#iblockdata) по указанной позиции.
- `RemoveBlockData` — Удаляет [IBlockData](block-data.md#iblockdata) по указанной позиции. 
- `ActivateBlock` — Активирует блок с [ITickingBlocData](block-data.md#itickingblockdata) по указанной позиции.
- `DeactivateBlock` — Деактивирует блок по указанной позиции.