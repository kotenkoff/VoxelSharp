# Рецепты

> [!NOTE]
> Всё ниже перечисленное находится в пространстве имен `VoxelSharp.API.Recipes` или `VoxelSharp.API.Recipes.Vanilla`


## IRecipe

Интерфейс, представляющий собой рецепт.

### Сигнатура
```csharp
public interface IRecipe
{
    RecipeMatch? TryCraft(CraftingGrid grid);
}
```

### Параметры TryCraft
- `grid` — Сетка, на которой надо найти рецепт.

### Возвращаемое значение
Возвращает [RecipeMatch], если на сетке удалось найти рецепт. Иначе, null.


## RecipeMath

Класс, представляющий собой результат крафта.

### Сигнатура
```csharp
public class RecipeMatch(ItemStack result, int[] consumedIndices)
{
    public ItemStack Result { get; } = result;
    public int[] ConsumedIndices { get; } = consumedIndices;
}
```

###  Поля класса
- `Result` — [Стак предметов](items.md#itemstack), полученный в результате крафта.
- `ConsumedIndices` — Массив индексов сетки, с которых был взят 1 предмет (т.е. решение за уменьшение предметов в слотах решает вызывающий).


## CraftingGrid

Класс сетки крафта.

### Сигнатура
```csharp
public class CraftingGrid(int width, int height)
{
    public int Width { get; }
    public int Height { get; }
    public int Size { get; }
    
    public ItemStack? this[int x, int y];
    public ItemStack? this[int index];

    public void Clear();
    
    public void ConsumeSlots(int[] indices);
    
    public int[] GetFilledIndices();
}
```

### Поля класса
- `Width` — Ширина сетки.
- `Height` — Высота сетки.
- `Size` — Размер сетки.

### Методы класса
- `Clear` — Очищает сетку.
- `ConsumeSlots` — Уменьшает стаки в указанных индексах (слотах) на 1.
- `GetFilledIndices` — Возвращает массив не пустых индексов (слотов).


## ISmeltingRecipe

Интерфейс, представляющий собой рецепт плавления.

### Сигнатура
```csharp
public interface ISmeltingRecipe
{
    public bool TrySmelt(Identifier input, out ItemStack? result, out float? time);
}
```

### Параметры TrySmelt
- `input` — Идентификатор предмета на входе.
- `result` — Результат переплавки.
- `time` — Время, нужное для переплавки.

### Возвращаемое значение
Возвращает `true`, если предмет на входе верный, а `false`, если не верный.


## RecipeRegistry

Регистр рецептов игры.

### Сигнатура
```csharp
public static class RecipeRegistry
{
    public static void Register(IRecipe recipe);
    public static void Register(ISmeltingRecipe smeltingRecipe);
    
    public static RecipeMatch? FindMatch(CraftingGrid grid);

    public static bool TryGetSmelting(Identifier input, out ItemStack? result, out float? time);
    
    public static IEnumerable<IRecipe> GetAllRecipes();
    public static IEnumerable<ISmeltingRecipe> GetAllSmelting();
}
```

### Методы класса
- `Register` — Регистрирует указанный рецепт.
- `FindMatch` — Возвращает [RecipeMatch](#recipemath) для указанной сетки. Возвращает `null`, если [RecipeMatch](#recipemath) не был найден.
- `TryGetSmelting` — Возвращает `true`, если для предмета на входе есть рецепт переплавки и кладет результат и время переплавки в `out` параметры.
- `GetAllRecipes` — Возвращает все [IRecipe](#irecipe) зарегистрированные в регистре.
- `GetAllSmelting` — Возвращает все [ISmeltingRecipe](#ismeltingrecipe) зарегистрированные в регистре.



## ShapedRecipe

Ванильная реализация [IRecipe](#irecipe) для рецепта, который имеет форму. Поддерживает только прямоугольные или квадратные рецепты.

### Сигнатура
```csharp
public class ShapedRecipe(ItemStack result, string[] pattern, Dictionary<char, Identifier> key)
    : IRecipe
{
    public RecipeMatch? TryCraft(CraftingGrid grid);
}
```

### Конструктор
- `result` — Результат крафта.
- `pattern` — Рисунок рецепта. К примеру `pattern: ["SSS", " S ", " S "]`. Пробел то пустой слот на сетке.
- `key` — Словарь, хранит пару: символ в `pattern` -> идентификатор предмета для крафта.


## ShapelessRecipe

Ванильная реализация [IRecipe](#irecipe) для бесформенного рецепта.

### Сигнатура
```csharp
public class ShapelessRecipe(ItemStack result, Dictionary<Identifier, int> ingredients) : IRecipe
{
    public RecipeMatch? TryCraft(CraftingGrid grid);
}
```

### Конструктор
- `result` — Результат крафта
- `ingredients` — Словарь, который хранит пару: идентификатор предмета для крафта -> его количество.