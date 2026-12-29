# Общие сведения

## Правила `Identifier`
`Identifier` можно получить методом `Identifier.Parse()` из пространства имен `VoxelSharp.API.Core`, который имеет 2-е перегрузки. \
Первая — `Identifier.Parse(string input)` — принимает одну строку, которая должна быть такой формы: `"namespace:path"`, где `namespace` это обычно id мода, а `path` имя того, что вы хотите добавить.

> [!WARNING]
> Исключением является идентификатор для текстур. Они имеют такой вид: `namespace:<assets>/texture.png`. `assets` не пишется, эта дириктория является корнем для поиска тексур. Тогда такой путь `moddir/assets/textures/img.png` нужно писать как `modid:textures/img.png`.

Вторая — `Identifier.Parse(string input, string defaultNamespace)` — работает как первая, но если в input нет `:` (только path), то подставляет defaultNamespace как namespace. Если `:` есть — defaultNamespace игнорируется. \
Пример: `Identifier.Parse("stone", "vanilla")` → `vanilla:stone`. `Identifier.Parse("mymod:ruby", "vanilla")` → `mymod:ruby`.

> [!IMPORTANT]
> `Identifier.Parse()` бросает `IdentifierException` на не валидной строке.

### Валидность строк
- Допустимые символы в namespace: `[a-z0-9_.]`.
- Допустимые символы в path: `[a-z0-9_./]`.
- Запрещено: `..`, ведущий/замыкающий `/`, пустой namespace/path, больше одного `:`.
- `vanilla` — зарезервирован
- Пустая строка/null → `IdentifierException`.