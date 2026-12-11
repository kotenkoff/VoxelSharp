# 📚 Полный архитектурный справочник по API и модам

Это большой документ. Сохраните его — он заменит десяток сообщений. Разбит на блоки: философия → структура API → каждый тип → события → манифест → загрузка → общение модов → пример.

---

## 🎯 Часть 1: Философия API

### Три принципа

**1. API — это контракт, не реализация.**
`VoxelSharp.API` содержит **только** типы, которые моддер будет использовать: интерфейсы, `record`-типы, статические реестры. **Никаких** зависимостей на `Raylib`, `System.IO` для ассетов, `VoxelSharp` (игру). Если появляется `using Raylib_cs` в API — вы тащите зависимость в моды. Запрещено.

**2. Всё, что моддер **реализует** — стабильно навсегда. Всё, что он **потребляет** — можно расширять.**
`IMod` реализуют моды → расширять нельзя (breaking change).
`IModContext` потребляют моды → расширять безопасно.
`BlockDefinition` создают моды → менять сигнатуру конструктора нельзя без `[Obsolete]`.

**3. Минимум публичных типов.**
Каждый `public` тип в API — это обещание «это не сломается». `internal` + `[InternalsVisibleTo("VoxelSharp")]` для всего, что нужно игре, но не моддеру (инвокеры событий, внутренние хелперы). Чем меньше поверхность — тем меньше обещаний.

### Что **не** попадает в API

- `World`, `Chunk`, `Player`, `Camera` — внутренности игры. Моддер не должен их видеть напрямую.
- `Raycaster`, `ChunkMesher`, `Vertex` — графика.
- `SaveSystem` — сохранение.
- Реализации `IModLogger`, `IModContext` — в игре.

### Что **обязательно** в API

- Контракты мода: `IMod`, `IModContext`, `IModLogger`.
- Типы данных: `ResourceLocation`, `BlockPos`, `TexturesIds`, `BlockDefinition`.
- Реестры: `BlockRegistry`, `ModServices`, `Vanilla`.
- События: `ModEvents`, `BlockBrokenArgs`, `BlockPlacedArgs`.
- Утилиты для моддеров: `IModLogger` (только интерфейс).

---

## 🏗️ Часть 2: Структура `VoxelSharp.API`

```
VoxelSharp.API/
├── Core/
│   ├── ResourceLocation.cs
│   ├── BlockPos.cs
│   └── IModLogger.cs
├── Blocks/
│   ├── BlockDefinition.cs
│   ├── TexturesIds.cs
│   ├── BlockRegistry.cs
│   └── Vanilla.cs
├── Modding/
│   ├── IMod.cs
│   ├── IModContext.cs
│   └── ModServices.cs
├── Events/
│   ├── ModEvents.cs
│   ├── BlockBrokenArgs.cs
│   └── BlockPlacedArgs.cs
└── Properties/
    └── AssemblyInfo.cs          # [InternalsVisibleTo("VoxelSharp")]
```

Всё это — **`public`** (то, что видит моддер). `internal` — только инвокеры событий и внутренние хелперы.

---

## 🧩 Часть 3: Каждый тип подробно

### 3.1 `ResourceLocation` — универсальный ID

**Что это:** `readonly struct` с двумя строками — `Namespace` и `Path`. Иммутабельный, value-equality для `Dictionary`.

**Поля/свойства:**
- `string Namespace` — `[a-z0-9_-]+`, зарезервирован `vanilla`.
- `string Path` — `[a-z0-9_-./]+`, без `..`, без ведущих/замыкающих `/`.
- `static ResourceLocation Parse(string)` — парсит, кеширует, возвращает struct.
- `static ResourceLocation Parse(string, string defaultNamespace)` — если нет `:`, использует default.
- `bool IsVanilla` — `Namespace == "vanilla"`.
- `override string ToString()` — `"namespace:path"`.
- `override Equals`/`GetHashCode` — по двум строкам.

**Кеш (interning):** `static ConcurrentDictionary<string, ResourceLocation>` внутри API. Первый `Parse("vanilla:stone")` → создаёт struct, кладёт в словарь. Второй → находит в словаре. Подстроки `"vanilla"` и `"stone"` тоже **интернируются** (одна ссылка на весь проект). Память: одна строка `"vanilla:stone"` на всё время жизни.

**Формат:** `namespace:path`. `vanilla:stone`, `rubymod:textures/blocks/ruby.png`. В `ToWorld`-координатах не участвует — это **логическое** имя, не путь к файлу.

**Где используется:**
- `BlockDefinition.Name` — ID блока.
- `TexturesIds.Top`/`Bottom`/`Side` — ID текстур в атласе.
- `ChunkPos` — **нет**, там `int`.
- `World.SetBlock` — принимает `ResourceLocation` (высокоуровневый API).
- Сейвы — **только** `ResourceLocation` (никогда `ushort`).

### 3.2 `BlockPos` — позиция блока

**Что это:** `readonly record struct` с тремя `int` (X, Y, Z). 12 байт. Иммутабельный.

**Зачем:** моддеру нужен «адрес блока в мире». Не `Vector3` (float → потери при округлении), не три отдельных `int` в каждом вызове (многословно). `BlockPos` — самоочевидно.

**Методы (опционально):**
- `BlockPos Add(int dx, int dy, int dz)` — смещение.
- `override ToString()` — `"(x, y, z)"` для логов.

**Не путать с `ChunkPos`.** `ChunkPos` — координаты **чанка** (раз в 16 блоков). `BlockPos` — координаты **блока**. Оба в API, потому что моддеру нужны оба (`context.World.GetChunkPos(pos)`).

### 3.3 `IModLogger` — логирование в моде

**Что это:** интерфейс с методами `Info`, `Warning`, `Error`. **Только контракт**, реализация — в игре.

**Зачем:** моддер хочет писать `ctx.Logger.Info("Loaded")`, но API не должен тянуть `Serilog`/`Microsoft.Extensions.Logging`. Поэтому интерфейс — в API, реализация — в игре. Это **стандартный** паттерн «separation of contract and implementation».

**Правило:** если вы завтра смените `Serilog` на `NLog` или свой логгер — API **не меняется**, моды **не перекомпилируются**. Реализация в игре — новая.

### 3.4 `TexturesIds` — три текстуры блока

**Что это:** `readonly struct` с тремя `ResourceLocation` — `Top`, `Bottom`, `Side`. **Всегда все три заполнены** (никогда `null`).

**Фабрики:**
- `TexturesIds.Uniform(ResourceLocation)` — все три = одна.
- `TexturesIds.Sides(top, bottom, side)` — все разные.

**Зачем фабрики:** моддер пишет `TexturesIds.Uniform(ResourceLocation.Parse("rubymod:ruby"))` — **один** `Parse`, три поля ссылаются на **тот же** struct (не три копии). Память: 3 указателя. Валидность: невозможно создать «полублок» с `null` в одном поле.

**Что **не** хранить:** `ushort` ID ячейки атласа. Только `ResourceLocation`. Атлас потом резолвит в UV.

### 3.5 `BlockDefinition` — описание блока

**Что это:** `class` (не `struct`), потому что регистрируется **один раз**, а ссылок на него — миллионы (из `Chunk.Blocks` через `BlockRegistry.GetDefinition`).

**Обязательные поля:**
- `ResourceLocation Name` — уникальный ID.
- `TexturesIds Textures` — три текстуры.

**Опциональные поля (на будущее):**
- `float Hardness` — прочность (по умолчанию 1.0).
- `bool IsSolid` — твёрдый (по умолчанию true).
- `int LightLevel` — светимость (0 = не светит, 15 = как фонарь).

**Поведения (на будущее):** моддер может добавить **опциональные** интерфейсы в `BlockDefinition`:
- `IOnPlaced? OnPlaced` — реакция на постановку.
- `IOnBroken? OnBroken` — реакция на ломание.
- `IRandomTick? RandomTick` — случайный тик (для роста травы).

Это **композиция** вместо наследования. `BlockDefinition` не наследуется — моддер **добавляет поведения** через поля. Это то, что Forge вводил через `Capabilities`, а вы делаете сразу.

**Правило API:** конструктор `BlockDefinition` **не меняется** после публикации. Если нужны новые поля — `[Obsolete]` старый конструктор, новый с дополнительными `optional` параметрами (default-значения).

### 3.6 `BlockRegistry` — реестр блоков

**Что это:** `static class` с двумя словарями:
- `Dictionary<ResourceLocation, ushort> _byId` — для `GetId`.
- `Dictionary<ushort, BlockDefinition> _byUshort` — для `GetDefinition`.
- `ushort _next` — автоинкремент, начиная с 1 (0 = воздух).

**Публичные методы:**
- `Register(BlockDefinition def)` — регистрирует, выдаёт `ushort`. Если `Name` уже занят — **исключение** (не «тихая перезапись»). Порядок регистрации **фиксирован** → `ushort`-ID стабильны.
- `RegisterSimple(string id, string texture)` — helper: `Uniform(Parse(texture))`.
- `RegisterSided(string id, top, bottom, side)` — helper: `Sides(Parse(top), Parse(bottom), Parse(side))`.
- `BlockDefinition GetDefinition(ushort id)` — для внутреннего использования.
- `BlockDefinition GetDefinition(ResourceLocation rl)` — для внешнего (моды, `World`).
- `ushort GetId(ResourceLocation rl)` — для внутреннего.
- `bool TryGetId(ResourceLocation rl, out ushort id)` — безопасный вариант.
- `bool IsRegistered(ResourceLocation rl)` — проверка без исключения.

**Внутренние методы (`internal`):**
- `InvokeRegisterEvents` — если добавите событие `BlockRegistered` (моддер может реагировать на регистрацию чужих блоков).
- `Reset` — для тестов.

**Ключевое правило:** `Register` **не** освобождает `ushort` при «дерегистрации». Нет «удаления блока» из реестра. Это гарантирует, что `ushort`-ID в сейвах **никогда** не переиспользуются.

**Правило `ushort`:** не более 65535 блоков. Для вашей игры — **более** чем достаточно. Если когда-то упрётесь — миграция на `uint` (но это breaking change в `Chunk.Blocks`, что уже **не** в API).

### 3.7 `Vanilla` — константы базовых блоков

**Что это:** `static class` в API с `public static readonly ResourceLocation` полями:
- `Air`, `Stone`, `Dirt`, `Grass`, `Bedrock`, ... (все базовые блоки).

**Инициализация:** каждый — `ResourceLocation.Parse("vanilla:...")` в статическом конструкторе. **Один раз** за жизнь процесса, независимо от реестра.

**Зачем:** моддер пишет `Vanilla.Stone`, а не `ResourceLocation.Parse("vanilla:stone")`. Автодополнение в IDE. Опечатка ловится **компилятором** (`Vanilla.Stnoe` не скомпилируется), а не в рантайме.

**Синхронизация:** `Vanilla` и `VanillaBlocks.RegisterAll()` (в игре) должны содержать **одни и те же** ID. Если добавили `vanilla:copper` в игру — добавьте в `Vanilla` **и** в `VanillaBlocks`. Это единственное место, где нужно держать синхрон.

**Что **не** хранить:** `BlockDefinition`. `Vanilla` — **только** `ResourceLocation`. Реестр — отдельно.

### 3.8 `IMod` — контракт мода

**Что это:** `public interface` с **двумя** методами (сейчас — с `OnLoad`; `OnReady` добавляем сразу, пока нет внешних модов):

```csharp
public interface IMod
{
    string Name { get; }
    string Author { get; }
    void OnLoad(IModContext context);
    void OnReady(IModContext context);   // ← добавить сразу
}
```

**`Name`/`Author`:** метаданные для UI списка модов. Должны совпадать с `manifest.json`.

**`OnLoad`:** мод **регистрирует своё** — блоки, текстуры, события. Не трогает чужое.

**`OnReady`:** мод **использует чужое** — `ModServices.TryGet`, подписки на чужие события. Вызывается **после** всех `OnLoad` → все моды уже зарегистрировали своё.

**Правило:** `IMod` **не расширяется** после публикации (breaking change). Новые фазы (`OnUnload`) — отдельные интерфейсы (`IModUnload`), проверка через `is`. Это то, что делают ASP.NET Core (`IHostedService`, `IStartupFilter` — каждая фаза отдельно).

**Что **не** делать:**
- ❌ `IModLogger Logger { get; set; }` — property injection, легко забыть инициализировать.
- ❌ `void Initialize(IModLogger logger)` — жёстко прибит к логгеру, ломается при расширении.
- ✅ **Только** `OnLoad(IModContext context)` — контекст расширяемый.

### 3.9 `IModContext` — точка расширения

**Что это:** `public interface`, который мод **потребляет**, но **не реализует** (реализация — в игре).

**Обязательные члены (минимум):**
- `IModLogger Logger { get; }` — логгер с префиксом мода.

**Будущие члены (добавлять по мере необходимости, **не ломает** старые моды):**
- `IEventBus Events { get; }` — если решите вынести события в шину.
- `string ModDirectory { get; }` — путь к папке мода (для `assets/`, `config/`).
- `IConfig Config { get; }` — типизированные настройки мода.
- `Random Random { get; }` — детерминированный RNG для генерации.

**Почему безопасно расширять:** моды **используют** `context.Logger`, но **не реализуют** `IModContext`. Если вы добавите `Events` — старые моды его не тронут, продолжат работать. Только те, кто хочет новое — перекомпилируются.

**Что **не** давать в контексте:**
- `World`, `Chunk`, `Player` — моддер получит доступ к внутренностям, сломает игру.
- Прямой `BlockRegistry` (статический — и так доступен).
- `Assembly`, `AppDomain` — небезопасно.

### 3.10 `ModServices` — реестр сервисов

**Что это:** `static class` в API, generic-реестр для **межмодового** общения.

```csharp
public static class ModServices
{
    public static void Register<T>(T service) where T : class;
    public static bool TryGet<T>(out T service) where T : class;
    public static void Unregister<T>() where T : class;
}
```

**Внутри:** `ConcurrentDictionary<Type, object>` — ключ `typeof(T)`, значение — экземпляр.

**Зачем:** мод A публикует `IRubyAPI` (свой интерфейс), мод B делает `ModServices.TryGet<IRubyAPI>(out var api)` → `true`/`false`. Работает **без прямой ссылки** B на A. B ссылается только на `A.API.dll` (интерфейсы), не на `A.dll` (реализация).

**Правило «API-подпроект»:** мод A публикует **две** DLL:
- `A.API.dll` — интерфейсы (`IRubyAPI`), `record`-типы, константы. **Без реализации, без зависимостей.**
- `A.dll` — реализация. Ссылается на `A.API` и на `VoxelSharp.API`.

Мод B ссылается **только** на `A.API.dll` при компиляции. Если `A.dll` не установлен у игрока — `TryGet<IRubyAPI>` вернёт `false`, B работает в fallback.

**Правило регистрации:** `Register` вызывается **в `OnLoad`** (сразу, как только реализация готова). `TryGet` — в `OnReady` (когда все `OnLoad` уже отработали).

**Правило уникальности:** второй `Register<T>` с тем же `T` — **исключение**. Не «тихая перезапись». Иначе два мода зарегистрируют `IRubyAPI`, и один молча победит — моддер не поймёт, почему его API не работает.

### 3.11 `ModEvents` — события ядра

**Что это:** `static class` с `public static event` полями. **Инвокеры — `internal` + `[InternalsVisibleTo("VoxelSharp")]`**.

**Типичные события (минимум):**
- `event Action<BlockBrokenArgs> BlockBroken` — блок сломан.
- `event Action<BlockPlacedArgs> BlockPlaced` — блок поставлен.
- `event Action<WorldTickArgs> WorldTick` — тик мира (на будущее).

**Почему `event`, а не `Action`-поле:** `event` запрещает вызов извне (`+=`/`-=` только). Моддер **не может** подделать событие: «блок сломан», когда его никто не ломал. Компилятор выдаст `CS0070` при попытке `ModEvents.BlockBroken.Invoke(...)` из мода.

**Почему `internal Invoke`:** `Invoke` — **только** для игры. `[InternalsVisibleTo("VoxelSharp")]` в `AssemblyInfo.cs` разрешает сборке `VoxelSharp.dll` (игре) вызывать `internal`-члены `VoxelSharp.API.dll`. Мод (`VoxelSharp.ExampleMod.dll`) — **не** имеет этого права, не может вызвать `Invoke`.

**Правило:** все инвокеры — `internal`, все события — `public`. Это **граница** между «игра вызывает» и «мод слушает».

### 3.12 `BlockBrokenArgs`/`BlockPlacedArgs` — аргументы событий

**Что это:** `class` (не `struct`) с `{ get; set; }` свойствами. Причина: моддер может **изменить** поля (например, `Cancel = true`), и игра прочитает **изменённое** значение. `struct` копировался бы при передаче в делегат, и `Cancel` не работал бы.

**Поля `BlockBrokenArgs`:**
- `BlockPos Position { get; }` — где сломали. Только для чтения.
- `BlockDefinition Block { get; }` — что сломали. **Не** `ushort`! Моддер хочет `args.Block.Name == "rubymod:ruby_block"`.
- `ResourceLocation BlockId { get; }` — на случай, если нужно только имя (быстрее, чем `Block.Name`).
- `Guid PlayerId { get; }` — кто сломал (на будущее, если несколько игроков).
- `bool Cancel { get; set; }` — если `true`, игра **не** ломает блок. Моддер может «запретить».
- `bool Handled { get; set; }` — если `true`, игра **не** применяет стандартную логику (дропы, звук). Моддер «забрал» событие.

**Разница `Cancel` и `Handled`:**
- `Cancel = true` — блок **остаётся**. «Отмена ломания».
- `Handled = true` — блок **ломается**, но без дропов/звука. «Своя логика».

**Правило:** `BlockBrokenArgs` не содержит `World`, `Chunk`, `Player` — только примитивы и `BlockDefinition`. Иначе моддер получит доступ к внутренностям и сломает игру.

**Правило расширения:** новые поля — **только** с `init` (не `set`), если не нужно менять. Или `{ get; }` (только для чтения). Расширение `Args` **не ломает** моды (они просто не используют новые поля).

---

## 🧵 Часть 4: Поток загрузки модов

### Фаза 0: Подготовка (в `Main`, до загрузки модов)

1. `Directory.SetCurrentDirectory(AppContext.BaseDirectory)` — фиксирует CWD.
2. `Directory.CreateDirectory("Mods")`, `Directory.CreateDirectory("saves")`.
3. `BlockRegistry.Register` базовых блоков через `VanillaBlocks.RegisterAll()`.
4. `TextureAtlas` — пока **не** грузить, подождём сканирования ассетов.

### Фаза 1: Сканирование манифестов

1. Найти все `Mods/*/manifest.json`.
2. Прочитать каждый, валидировать JSON: `id` по `[a-z0-9_-]+`, `version` — SemVer, `entrypoint` — непустой.
3. Если манифест невалиден — **отказ** мода с логом, продолжаем с остальными.
4. Если `id` зарезервирован (`vanilla`) — отказ.
5. Если два мода с одним `id` — **отказ обоим** с громкой ошибкой (не «первый побеждает»).

### Фаза 2: Граф зависимостей

1. Узлы — `id` модов. Рёбра — `dependencies` (hard) и `loadAfter`/`loadBefore` (порядок).
2. Проверить каждый `dependencies.<id>`:
   - Существует среди загружаемых.
   - Версия удовлетворяет SemVer-диапазону (`^2.0.0` = `>=2.0.0 <3.0.0`).
3. Если не существует или версия не подходит — **отказ** мода.
4. Проверить циклы (`A → B → A`) — DFS или Kahn's algorithm. Цикл → **отказ** всех модов в цикле.

### Фаза 3: Топологическая сортировка

1. Kahn's algorithm: узлы с in-degree = 0 → в очередь, вынимаем, уменьшаем in-degree соседей.
2. Результат — **порядок загрузки**, где все `dependencies` идут **до** зависимых.
3. `loadAfter`/`loadBefore` — рёбра с **низким приоритетом**. Если конфликтуют с hard-зависимостями — hard побеждает.

### Фаза 4: Сканирование ассетов

1. Для каждого мода — `Mods/<Mod>/assets/` → рекурсивный обход `*.png`.
2. Для каждого файла — вычислить `ResourceLocation`: `"<modid>:<path>"` где `<path>` — от `assets/`.
3. Для базовой игры — `Resources/assets/` → `"vanilla:<path>"`.
4. Собрать **один** список `(ResourceLocation, physicalPath)`.

### Фаза 5: Сборка атласа

1. Взять все `(ResourceLocation, physicalPath)`.
2. Упаковать в атлас (сетка или skyline, padding 1–2px).
3. Заполнить `Dictionary<ResourceLocation, UvIndex>`.
4. `TextureAtlas` готов. `BlockDefinition.GetUv` теперь работает.

### Фаза 6: Загрузка модов (в порядке сортировки)

1. `Assembly.LoadFrom("Mods/<Mod>/<dll>")` — загрузить сборку.
2. Найти `entrypoint` по **имени** (`assembly.GetType(entrypoint)`), **не** сканировать все типы.
3. `Activator.CreateInstance` → проверить `is IMod`.
4. Создать `ModContext(mod)` (в игре, `internal`).
5. `mod.OnLoad(context)` — **все** моды по очереди.

### Фаза 7: `OnReady` (после всех `OnLoad`)

1. Пройти по всем загруженным модам.
2. `mod.OnReady(context)` — **все** моды.

### Фаза 8: Старт игры

1. Игровой цикл.
2. `World.Update` вызывает `ModEvents.InvokeWorldTick(...)`.
3. Рейкаст при клике → `BlockBroken` → `World.SetBlockAndRemesh` → `ModEvents.InvokeBlockBroken(...)`.

---

## 📄 Часть 5: `manifest.json` — полная схема

### Минимум

```json
{
  "id": "rubymod",
  "name": "Ruby Mod",
  "version": "1.0.0",
  "author": "Sergey",
  "entrypoint": "RubyMod.RubyModMain"
}
```

### Полный

```json
{
  "id": "rubymod",
  "name": "Ruby Mod",
  "version": "1.0.0",
  "authors": ["Sergey"],
  "description": "Adds rubies, ruby tools, ruby armor",
  "homepage": "https://github.com/sergey/rubymod",
  "license": "MIT",
  "entrypoint": "RubyMod.RubyModMain",
  "gameVersion": ">=0.5.0 <1.0.0",
  "dependencies": {
    "vanilla": ">=0.5.0"
  },
  "optionalDependencies": {
    "foodmod": ">=1.5.0",
    "energymod": "^2.0.0"
  },
  "loadAfter": ["foodmod"],
  "loadBefore": ["someothermod"]
}
```

### Правила валидации

- `id` — `[a-z0-9_-]+`, не `vanilla`, уникален.
- `version` — SemVer (`\d+\.\d+\.\d+(-...)?`).
- `entrypoint` — `"Namespace.ClassName"`, класс найден в DLL, реализует `IMod`.
- `gameVersion` — SemVer-диапазон, совпадает с текущей версией API.
- `dependencies.<id>` — SemVer-диапазон, мод существует, версия удовлетворяет.
- `optionalDependencies.<id>` — то же, но **не** блокирует загрузку.
- `loadAfter`/`loadBefore` — список `id`, моды существуют (иначе **warning**, не отказ).

### SemVer-диапазоны

- `1.2.3` — точно `1.2.3`.
- `^1.2.3` — `>=1.2.3 <2.0.0` (major).
- `~1.2.3` — `>=1.2.3 <1.3.0` (minor).
- `>=1.0.0 <2.0.0` — явный.
- `*` — любая (не рекомендуется).

**Правило:** `^` и `~` — стандарт. Если моддер написал `^2.0.0` — он говорит «я проверен с 2.x, но не 3.x». Если 3.0.0 выйдет — мод **не загрузится** с ошибкой. Это **осознанное** требование, а не баг.

---

## 🤝 Часть 6: Общение модов — три паттерна

### Паттерн 1: Service Registry (для «A использует B»)

**Сценарий:** мод B («Машины») хочет использовать API мода A («Энергия»).

**Структура:**
- `A.API.dll` — `IEnergyStorage`, `EnergyPacket` (интерфейсы, record-типы). Без реализации.
- `A.dll` — `EnergyStorageImpl`, `EnergyNetwork`. Ссылается на `A.API` и на `VoxelSharp.API`.

**В моде A (`OnLoad`):**
```
var api = new EnergyStorageImpl();
ModServices.Register<IEnergyStorage>(api);
```

**В моде B (`csproj`):** `<ProjectReference Include="A.API.dll"><Private>false</Private></ProjectReference>`.

**В моде B (`OnReady`):**
```
if (ModServices.TryGet<IEnergyStorage>(out var energy)) {
    // используем energy
} else {
    // A не установлен — fallback
}
```

**Почему `OnReady`, а не `OnLoad`:** B может загрузиться **раньше** A. В `OnLoad` `TryGet` вернёт `false`, и B решит «A нет» **навсегда**. `OnReady` вызывается **после** всех `OnLoad` — A уже зарегистрировал API.

**Hard vs soft:**
- Если B **бесполезен** без A → `dependencies: { "energymod": "^1.0" }` в манифесте. B **не** загрузится без A, `TryGet` в `OnLoad` всегда `true`.
- Если B **полезен** без A → `optionalDependencies: { "energymod": "^1.0" }`. B загрузится, `TryGet` в `OnReady` — `true`/`false`.

### Паттерн 2: События (для «A узнаёт о действиях B»)

**Сценарий:** мод A («Квесты») хочет знать, когда игрок крафтит рубин (мод B).

**Вариант 1: общее событие в API игры (`ModEvents.RubyCrafted`).**
- Плюс: просто.
- Минус: «загрязняет» API игры специфичным для мода событием.

**Вариант 2: событие в `B.API.dll`.**
- `B.API.dll` содержит `class RubyEvents { public static event Action<RubyCraftedArgs> Crafted; }`.
- Мод A ссылается на `B.API.dll`, подписывается на `RubyEvents.Crafted`.
- Если B не установлен — `RubyEvents` **не существует** (класс в DLL, которой нет). A должен проверить `TryGet` перед подпиской или использовать lazy-подписку через `IRubyAPI`.

**Правило:** если событие общее (тик мира, ломание блока, спавн моба) — в `ModEvents` API игры. Если специфичное для мода — в `B.API.dll`.

### Паттерн 3: Capabilities (для «работать с любым объектом, имеющим X»)

**Сценарий:** мод A («Энергия») хочет, чтобы **любой** блок (не только его) мог быть источником энергии. Мод B («Машины») хочет работать с **любым** блоком, у которого есть энергия.

**Forge Capabilities:** каждый блок может иметь «возможности» (`IEnergyStorage`), и моддер спрашивает `block.GetCapability<IEnergyStorage>()`. Если блок не имеет — `null`.

**В вашем API:**
- `BlockDefinition` имеет `Dictionary<Type, object> _capabilities`.
- `bool TryGetCapability<T>(out T cap)` — ищет в словаре.
- Мод A при регистрации блока: `def.AddCapability<IEnergyStorage>(new MyEnergy())`.
- Мод B: `if (def.TryGetCapability<IEnergyStorage>(out var e)) { ... }`.

**Сложность:** высокая. `Dictionary<Type, object>` — boxing для value-типов. `TryGetCapability<T>` — рефлексия? Нет, generic с `as T` — быстро.

**Совет:** **не делайте сейчас**. Это следующий уровень, если захотите «мод на энергию» + «мод на машины» **без** жёсткой связи. Forge ввёл capabilities именно потому, что без них моды A и B тянут друг друга напрямую.

### Решение проблемы «A загрузился раньше B»

**Правило:** `OnLoad` — регистрация **своего**. `OnReady` — использование **чужого**. Между ними — все `OnLoad` отработали, всё зарегистрировано.

**Что **не** делать:**
- ❌ Прямые ссылки `A → B` без `A.API.dll`. Ломается у пользователя без B.
- ❌ `Activator.CreateInstance` по имени типа B — рефлексия, хрупко, медленно.
- ❌ Статические поля для «глобального» общения — нет контракта, ловушка порядка инициализации.
- ❌ Циклические зависимости (`A → B → A`) — отказ обоим.

---

## 🧪 Часть 7: Пример мода от нуля

### `manifest.json` (`Mods/RubyMod/manifest.json`)

```json
{
  "id": "rubymod",
  "name": "Ruby Mod",
  "version": "1.0.0",
  "author": "Sergey",
  "entrypoint": "RubyMod.RubyModMain",
  "gameVersion": ">=0.5.0"
}
```

### `RubyModMain.cs`

```csharp
using VoxelSharp.API.Modding;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;

namespace RubyMod;

public class RubyModMain : IMod
{
    public string Name => "Ruby Mod";
    public string Author => "Sergey";

    public void OnLoad(IModContext ctx)
    {
        ctx.Logger.Info("Загрузка Ruby Mod...");

        // Регистрация блоков — СВОЁ
        BlockRegistry.RegisterSimple(
            "rubymod:ruby_block",
            "rubymod:textures/blocks/ruby_block");

        BlockRegistry.RegisterSimple(
            "rubymod:ruby_ore",
            "rubymod:textures/blocks/ruby_ore");

        ctx.Logger.Info("Зарегистрировано 2 блока");
    }

    public void OnReady(IModContext ctx)
    {
        // Использование ЧУЖОГО — здесь, а не в OnLoad
        if (ModServices.TryGet<IFoodAPI>(out var food))
        {
            ctx.Logger.Info("FoodMod найден, интеграция");
            // зарегистрировать рубиновую еду через food API
        }
        else
        {
            ctx.Logger.Info("FoodMod не найден, работаем без него");
        }

        // Подписка на события ядра
        ModEvents.BlockBroken += OnBlockBroken;
    }

    private void OnBlockBroken(BlockBrokenArgs args)
    {
        // Реакция на ломание любого блока
        if (args.BlockId == ResourceLocation.Parse("rubymod:ruby_ore"))
        {
            // выпал рубин — но мы это делаем через поведение блока,
            // а не через событие. Событие — для интеграций.
        }
    }
}
```

### `RubyMod.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="..\VoxelSharp.API\VoxelSharp.API.csproj">
      <Private>false</Private>
    </ProjectReference>
  </ItemGroup>
</Project>
```

### Сборка и установка

```bash
dotnet build RubyMod -c Release
mkdir -p VoxelSharp/bin/Debug/net10.0/Mods/RubyMod
cp RubyMod/bin/Release/net10.0/RubyMod.dll VoxelSharp/bin/Debug/net10.0/Mods/RubyMod/
cp RubyMod/manifest.json VoxelSharp/bin/Debug/net10.0/Mods/RubyMod/
cp -r RubyMod/assets VoxelSharp/bin/Debug/net10.0/Mods/RubyMod/
dotnet run --project VoxelSharp
```

В консоли: `[RUBY MOD] [INFO] Загрузка Ruby Mod...`, `[RUBY MOD] [INFO] Зарегистрировано 2 блока`. В игре — блоки `rubymod:ruby_block` в реестре, доступны через `Vanilla`-подобный класс мода (или через строку).

---

## 💎 Часть 8: Чек-лист перед публикацией API

- [ ] `VoxelSharp.API` **не** ссылается на `Raylib`, `VoxelSharp` (игру), `System.Drawing`, ничего графического.
- [ ] Все `public` типы — **только** то, что нужно моддеру. `internal` — инвокеры событий, внутренние хелперы.
- [ ] `[assembly: InternalsVisibleTo("VoxelSharp")]` в `AssemblyInfo.cs`.
- [ ] `IMod` — **минимальный**, стабильный. Новые фазы — отдельные интерфейсы.
- [ ] `IModContext` — точка расширения. Новые члены — сюда.
- [ ] `ModEvents` — `public event`, `internal Invoke`. Моддер не может подделать.
- [ ] `BlockBrokenArgs` — `class`, `Cancel`/`Handled` — `set`. Только примитивы и `BlockDefinition`.
- [ ] `ResourceLocation` — `readonly struct`, кеш (interning), строгий парсинг.
- [ ] `TexturesIds` — `Uniform`/`Sides` фабрики, всегда все три поля.
- [ ] `BlockDefinition` — `class`, `ResourceLocation` для текстур (не `ushort`).
- [ ] `BlockRegistry` — два словаря, `ushort` внутри, `ResourceLocation` снаружи.
- [ ] `Vanilla` — только `ResourceLocation` константы.
- [ ] `ModServices` — generic реестр, `Register` в `OnLoad`, `TryGet` в `OnReady`.
- [ ] `manifest.json` — обязателен, `id`/`version`/`entrypoint` валидируются.
- [ ] SemVer-диапазоны (`^`, `~`) — стандарт.
- [ ] `[Obsolete]` перед удалением любого `public` члена.
- [ ] Документация (`///`) на **английском**, если планируете международных моддеров.

---

## 🎯 Итог

Это **полный** архитектурный справочник. Ключевые принципы:

1. **API — контракт**, не реализация. Ноль зависимостей на игру и графику.
2. **`IMod` стабилен** (реализуется), **`IModContext` расширяем** (потребляется).
3. **`OnLoad` — своё, `OnReady` — чужое.** Порядок загрузки детерминирован.
4. **`ResourceLocation`** — единственный публичный ID. `ushort` — внутренний.
5. **`event` + `internal Invoke`** — моддер не подделает события.
6. **`manifest.json`** — источник истины, читается **до** DLL.
7. **Service Registry** + **API-подпроект** — для межмодового общения.
8. **`[Obsolete]` + SemVer** — политика эволюции API.

Начните с `VoxelSharp.API`: `ResourceLocation` → `BlockDefinition`/`TexturesIds` → `BlockRegistry` → `IMod`/`IModContext`. **Только контракты**, без реализации. Когда API компилируется **сам по себе** (без ссылок на игру) — переходите к `VoxelSharp` (игра). Это тот порядок, который спасёт вас от «API, которое тянет пол-игры».




# Пометки
- Не деблировать Name/Author в IMod
- Разделить IMod с IModReady