# Общие сведения

## Правила `Identifier`
`Identifier` можно получить методом `Identifier.Parse()`, который имеет 2-е перегрузки. \
Первая — `Identifier.Parse(string input)` \
принимает одну строку, которая должна быть такой формы: `"namespace:path"`, где `namespace` это обычно id моды, а `path` имя.

> [!WARNING]
> Исключением является идентификатор для текстур. Они имеют такой вид: `namespace:<assets>/texture.png`. `assets` не пишется, эта дириктория является корнем для поиска тексур. Тогда такой путь `moddir/assets/textures/img.png` нужно писать как `modid:textures/img.png`.

Вторая — `Identifier Parse(string input, string defaultNamespace)`, \
которая работает так же, как и первая, но принимает `namespace` и `path` раздельно.

> [!IMPORTANT]
> `Identifier.Parse()` кидает `IdentifierException` на не валидной строке.