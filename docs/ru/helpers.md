# Хелперы

> [!NOTE]
> Все ниже перечисленное находится в пространстве имен `VoxelSharp.API.Helpers`.

## BlockItems

Статический хелпер класс, уменьшающий длинный код для большинства моментов по регистрации блоков вместе с предметами.

### Сигнатура
```csharp
public static class BlockItems
{
    public static void RegisterSimple(string id, string texture);
    public static void RegisterSimple(Identifier id, string texture);
    public static void RegisterSimple(Identifier id, Identifier texture);
    
    
    public static void RegisterSided(string id, string top, string bottom, string side);
    public static void RegisterSided(Identifier id, Identifier top, Identifier bottom, Identifier side);


    public static void RegisterSimpleWithBlockDef(BlockDefinition blockDef, string itemTexture);
    public static void RegisterSimpleWithBlockDef(BlockDefinition blockDef, Identifier itemTexture);

    public static void RegisterWithDefs(BlockDefinition blockDef, ItemDefinition itemDef);
}
```

### Методы класса
- `RegisterSimple` — Сам создает и регистрирует определения блока и предмета с одинаковым идентификатором. Блок при добыче падет как свой предмет, а предмет ставит блок.
- `RegisterSided` — Вариант для блока с разными текстурами по сторонам. Предмет получает текстуру верха (`top`).
- `RegisterSimpleWithBlockDef` — Вариант для регистрации блока с указанным [BlockDefinition](blocks.md#blockdefinition) и простого предмета, который просто ставит этот блок.
- `RegisterWithDefs` — Вариант для регистрации блока с указанным [BlockDefinition](blocks.md#blockdefinition) и предмета с указанным [ItemDefinition](items.md#itemdefinition).