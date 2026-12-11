Хорошо. Это будет **полный архитектурный справочник** для переписывания — всё, что мы обсудили, структурированное, без готового кода, но с чёткими решениями. Сохраните это сообщение, оно — ваш план.

---

## 📁 Структура решения

```
MyMinecraft.sln
├── MyMinecraft/                     # Игра (exe)
│   ├── Program.cs                   # Main, только инициализация
│   ├── Core/                        # Game loop, GameTime
│   ├── World/                       # World, Chunk, ChunkPos, Generator, SaveSystem
│   ├── Graphics/                    # TextureAtlas, Chunker, Camera, Vertex
│   ├── Player/                      # Player, Controller, Raycaster, Aabb
│   ├── Modding/                     # ModLoader, ModContext, GameModLogger, ResourceScanner
│   └── Resources/                   # Ассеты (копируются в output)
│       └── atlas.png
├── MyMinecraft.Modding/             # API (dll) — БЕЗ зависимостей на Raylib/игру
│   ├── IMod.cs
│   ├── IModContext.cs
│   ├── IModLogger.cs
│   ├── ResourceLocation.cs
│   ├── Blocks/                      # BlockRegistry, BlockDefinition, TexturesIds, Vanilla
│   └── Events/                      # ModEvents, BlockBrokenArgs, BlockPlacedArgs
├── MyFirstMod/                      # Тестовый мод (ProjectReference → Modding only)
├── README.md
└── .gitignore                       # bin/, obj/, Mods/, saves/
```

**Не создавайте `src/` и `Common/`.** Два проекта + тестовый мод. Плоская структура.

---

## 🧠 Типы: struct vs class (главное)

| Тип | Вид | Почему |
|---|---|---|
| `ChunkPos`, `BlockPos` | `readonly record struct` | 8–12 байт, копировать дёшево, value-equality для ключей |
| `ResourceLocation` | `readonly struct` | 2 строки, ключ в `Dictionary` без аллокаций |
| `TexturesIds` | `readonly struct` (с `Uniform`/`Sides` фабриками) | 3 ссылки, всегда все заполнены |
| `Vertex` | `struct` | Требование Raylib, ~36 байт |
| `Aabb` | `struct` | 24 байта, копируется на каждом кадре |
| `Chunk` | `class` | Большой массив, мутабельный, ссылается везде |
| `World` | `class` | То же |
| `BlockDefinition` | `class` | Регистрируется один раз, миллионы ссылок на один объект |
| `Player` | `class` | Мутабельный |
| `IMod`-реализации | `class` | По определению |

**`record` не влияет на память** — только на `Equals`/`GetHashCode`/`with`. Место хранения определяет `struct` vs `class`.

**Параметры:** по умолчанию всё копируется. Для `class` — копируется указатель (8 байт). Для `struct` — все поля. `in`-параметр — только для горячих путей с большими struct (Vertex, Aabb). Не оптимизируйте раньше времени.

---

## 🏷️ ResourceLocation — единственный публичный ID

- Формат: `namespace:path` (`"vanilla:stone"`, `"rubymod:textures/blocks/ruby.png"`).
- Namespace: `a-z0-9_-`, `vanilla` зарезервирован.
- Path: `a-z0-9_-./`, без `..`, без ведущих/замыкающих `/`.
- Парсится **один раз** при регистрации, **не в горячем пути**.
- `Parse` кеширует результат (interning) — повторный вызов возвращает ту же ссылку.
- `ushort` — **внутренний** ID в `Chunk.Blocks`. Снаружи — только `ResourceLocation`.

**Двойной словарь в реестре:**
- `Dictionary<ResourceLocation, ushort>` — для `GetId`.
- `Dictionary<ushort, BlockDefinition>` — для `GetDefinition`.

---

## 🗂️ Реестр блоков и Vanilla

- `BlockRegistry.Register(BlockDefinition)` — явная регистрация, **всегда**.
- Порядок **фиксирован** → стабильные `ushort`-ID → сейвы не «поедут».
- Helper-методы (`RegisterSimple`, `RegisterSided`) — уменьшают boilerplate, но остаются явными.
- **Никакой рефлексии/атрибутов** — порядок недетерминирован, отладка адская.
- `Vanilla` в `MyMinecraft.Modding` — только `ResourceLocation` константы (`Vanilla.Stone`, `Vanilla.Air`). Не `BlockDefinition`.
- `Chunk.Blocks` — `ushort[]`, `0` = воздух (`vanilla:air`).

---

## 🎨 Текстуры и атлас

- **Динамический атлас** (не статический).
- Сканер проходит `Resources/` (namespace `vanilla:`) и `Mods/<Mod>/assets/` (namespace `<modid>:`).
- Ключ атласа — **логический ID** (`ResourceLocation`), не физический путь.
- `BlockDefinition` хранит **логические ID** текстур (`TexturesIds` со строками/`ResourceLocation`).
- `TextureAtlas.GetUv(ResourceLocation)` — один `Dictionary.TryGetValue` в горячем пути.
- **Fallback** на missing-texture (ярко-розовый) при отсутствии PNG — не крашить.
- **Padding 1–2px** между ячейками — иначе швы от билинейной фильтрации.
- `modid` = имя папки (нижний регистр). Уникальный. `vanilla` зарезервирован.

---

## 🌍 Мир и чанки

- Чанк 16×16×16, блоки в `ushort[4096]`, индекс `x + z*16 + y*256`.
- Кросс-чанковый мешинг: `BuildMesh` читает 3×3 соседей через кеш.
- **Перестройка соседей нужна** — только если блок на границе (`lx`/`lz` == 0 или 15). Внутри чанка — один чанк.
- `ushort`-ID внутри, `ResourceLocation` на границе «игрок ↔ мир» и «мир ↔ диск».
- **`Directory.SetCurrentDirectory(AppContext.BaseDirectory)`** в начале `Main` — обязательно. Все пути относительны output.
- `<Content Include="Resources/**" CopyToOutputDirectory="PreserveNewest">` в `.csproj`.
- `Mods/`, `saves/` — создаются при старте рядом с `.exe`.

---

## 💾 Сохранение

- **Per-chunk файлы**: `saves/world1/chunk_X_Z.bin` (позиция в имени).
- **Не** сохранять `ushort[]` «сырым» — порядок регистрации может измениться. Правильно:
  - **Палитра на чанк**: список уникальных `ResourceLocation` + `ushort[]` индексов.
  - Или сериализовать как `ResourceLocation[]` (прототип).
- Сохранять при **выгрузке** чанка (не только при выходе) — иначе потеряете постройки вдали.
- `SaveSystem.TryLoadChunk` вызывается при создании чанка; `SaveChunk` — при выгрузке; `SaveAll` — при выходе.
- `FileMode.OpenOrCreate`, не `Open` — иначе краш на первом запуске.
- Не использовать `BinaryReader.PeekChar()` для бинарных данных — он ломается на `0xFF`.
- Dirty flag — оптимизация на потом.

---

## 🧵 Многопоточность (конвейер)

```
[Генерация] → фоновые потоки (Parallel.For) → Channel<Chunk>
[Мешинг]    → фоновые потоки (Task)         → Channel<ReadyMesh>
[GPU upload] → ГЛАВНЫЙ поток (while TryDequeue + UploadMesh)
[Рендер]     → ГЛАВНЫЙ поток
```

- **`Channel<T>`** для конвейера (лучше `ConcurrentQueue`).
- `Parallel.For` — для генерации пачки чанков.
- **Ноль аллокаций в кадре:** `struct`, `ArrayPool<T>`, `Span<T>`, никаких LINQ/`new` в горячих путях.
- Воркер **оборачивать в `try/catch`** и **не пробрасывать** — иначе один сбой убивает поток и все чанки.
- При де-кве `readyMeshes` — проверять `ContainsKey` (чанк мог быть выгружен, пока строился).

---

## 🧍 Игрок и физика (на будущее)

- **AABB** для коллизии: `Player` 0.6×1.8×0.6, `Min/Max` или `Center/HalfSize`.
- Проверка: `a.Min.X < b.Max.X && a.Max.X > b.Min.X && ...` (строгое `<`/`>`).
- `CollidesWithWorld` — обход блоков в диапазоне AABB, `-0.0001f` от `Max` для точных касаний.
- **Движение по осям отдельно** (X → Y → Z) — иначе «залипание» на углах. Скольжение вдоль стен.
- **Sub-stepping** (`MAX_STEP = 0.2f`) — защита от «проваливания» при больших `delta`.
- `IsGrounded` — при движении вниз упёрлись → `true`.
- Гравитация: `velocity.Y -= 9.8f * dt`. Прыжок: `if (grounded && Space) velocity.Y = 8f`.
- `delta * dt` — скорость не зависит от FPS.

---

## 🔌 Моддинг API

**Поток загрузки (порядок фаз!):**
1. Сканировать `Mods/` → найти все `.dll` + `assets/`.
2. `Assembly.LoadFrom` — загрузить сборки, **не вызывая `OnLoad`**.
3. Собрать namespace'ы (`modid` = имя папки).
4. Сканировать `Resources/` и `Mods/*/assets/` → один список `(logicalId, path)`.
5. Собрать атлас (упаковать все PNG).
6. Вызвать `OnLoad(context)` каждого мода.

**Контракт мода:**
```csharp
public interface IMod
{
    string Name { get; }
    string Author { get; }
    void OnLoad(IModContext context);
}

public interface IModContext
{
    IModLogger Logger { get; }
    // на будущее: Events, ModDirectory, Config
}
```

**Не передавать через `IMod` свойства-мутаторы (`Logger { get; set; }`)** — `OnLoad(IModContext)` расширяем без ломания сигнатуры.

**`ModContext` — в игре** (`internal sealed`), `IModContext` — в API. Реализация `IModLogger` — в игре (`GameModLogger`).

**События — `event` + `[InternalsVisibleTo]`:**
```csharp
// В API:
public static class ModEvents
{
    public static event Action<BlockBrokenArgs>? BlockBroken;
    internal static void InvokeBlockBroken(BlockBrokenArgs args) => BlockBroken?.Invoke(args);
}
// В MyMinecraft.Modding.csproj:
[assembly: InternalsVisibleTo("MyMinecraft")]
```
- `event` **запрещает** вызов извне (`+=`/`-=` только).
- `internal Invoke` + `InternalsVisibleTo` — игра вызывает, мод нет.
- Мод **не может** подделать событие.

**`BlockBrokenArgs`** — `class`, поля `{ get; set; }`: `BlockPos`, `BlockDefinition`, `Player`, `Cancel`. **Не передавать** `World`, `Chunk`. Только примитивы и `BlockDefinition`.

---

## 📦 Распространение и версионирование

**SemVer:** `MAJOR.MINOR.PATCH`.
- **MAJOR** — breaking changes (удалён метод, изменена сигнатура, добавлен абстрактный член интерфейса).
- **MINOR** — новые фичи с обратной совместимостью.
- **PATCH** — багфиксы.

**Безопасно (моды не перекомпилировать):**
- Добавление типов, методов, свойств, перегрузок.
- Добавление члена в интерфейс с **реализацией по умолчанию**.
- Изменение `struct` → `readonly struct`.

**Ломает (нужна перекомпиляция):**
- Удаление типа/члена.
- Изменение сигнатуры метода.
- Добавление **абстрактного** члена в интерфейс.
- Изменение типа поля (`int` → `long`).

**`[Obsolete]` перед удалением:** в MINOR помечаете `[Obsolete("Use X instead")]`, в следующем MAJOR удаляете.

**Документация (XML `///`):** на английском — если планируете международных моддеров; на русском — для внутреннего. Начните с того, на котором думаете.

---

## 🎯 Порядок переписывания (по шагам, каждый работает)

1. `dotnet new` — три проекта + `.sln`. `git init`. `.gitignore`.
2. `MyMinecraft.Modding`: `ResourceLocation` + `TexturesIds` + `BlockDefinition` + `BlockRegistry` + `Vanilla`. **Никаких зависимостей.**
3. `MyMinecraft`: `Program` (`SetCurrentDirectory`, `InitWindow`), `Game`, пустой цикл. **Запускается — окно есть.**
4. `Chunk`, `ChunkPos`, `World` — данные + `GenerateFlat`.
5. `TextureAtlas` + `Vertex` + `ChunkMesher` + `UploadChunkMesh`. **Куб на экране.**
6. `ResourceLocation` в `BlockDefinition`, `RegisterSimple`/`RegisterSided`, `VanillaBlocks.RegisterAll`. **Куб с текстурой из атласа.**
7. Динамический атлас: сканер `Resources/` + `Mods/`, упаковка, fallback. **Своя текстура работает.**
8. Воркер + `Channel` + `UpdateChunks` (радиус 3–4). **Летание без фризов.**
9. `SaveSystem` (per-chunk, палитра или `ResourceLocation[]`). **Перезапуск — мир сохранился.**
10. `FreeCamera` → `Player` + `Aabb` + `CollidesWithWorld` + `MoveSwept`. **Ходим, падаем.**
11. `Raycaster` (DDA) + обводка + хотбар (`ResourceLocation[]`) + `SetBlockAndRemesh`. **Ставим/ломаем.**
12. `IMod` + `IModContext` + `ModLoader` (`Assembly.LoadFrom`) + `GameModLogger`. **Тестовый мод грузится.**
13. `ModEvents` + `[InternalsVisibleTo]` + `BlockBrokenArgs`. **Мод реагирует на ломание.**

**Правило:** каждый шаг проверяем **глазами**, коммитим, не переходим к следующему.

---

## ⚠️ Ловушки, которые мы прошли

1. **Back-face culling** — сплошной чанк изнутри не виден, камера должна быть снаружи.
2. **`LoadMaterialDefault`** — не `new Material()`.
3. **`VerticesAs<T>` vs `IndicesAs<T>`** — не перепутать.
4. **`AllocVertices`/`AllocTexCoords`/`AllocNormals`/`AllocColors`/`AllocIndices`** — все нужны, иначе GPU читает мусор.
5. **UV: `V=0` сверху, `V=1` снизу** — для правильной ориентации текстур.
6. **`cell / _atlasCellsX`, не `_atlasCellsY`** — Y-координата клетки через X-столбцы.
7. **`chunk.Get(x, y, z)`** с локальными координатами, `World.GetBlock` — с мировыми.
8. **`SetBlock`: `wx - cpos.X * SIZE, wy, wz - cpos.Z * SIZE`** — не `wx = ...`.
9. **`lz = wz`, а не `wy`** — не перепутать оси.
10. **`pos.Z + dz`, не `pos.Z + dx`** — кеш 3×3 соседей.
11. **`if (chunk == null) return 0`** — на границе загруженного мира.
12. **`try/catch` в воркере без `throw`** — иначе поток умирает.
13. **`ContainsKey` при де-кве `readyMeshes`** — чанк мог быть выгружен.
14. **`Directory.SetCurrentDirectory(AppContext.BaseDirectory)`** — иначе «на ноутбуке не работает».
15. **`FileMode.OpenOrCreate`** — не `Open` (краш на первом запуске).
16. **`PeekChar` на бинарных данных** — теряет данные на `0xFF`.
17. **`internal` + `InternalsVisibleTo`** — для инвокеров событий (`event` сам запрещает внешний вызов).
18. **`<ProjectReference>` с `<Private>false</Private>`** — не копировать API к моду.
19. **`TexturesIds.Uniform`** — один `Parse`, три ссылки на один объект.

---

## 💎 Что НЕ делать (итог)

- ❌ `src/` и `Common/` — рано.
- ❌ Глубокие иерархии наследования (`Block → ContainerBlock → ...`).
- ❌ Рефлексия для регистрации блоков.
- ❌ `BlockDefinition` в хотбаре (только `ResourceLocation`).
- ❌ `ushort` на границе «игрок ↔ мир» и «мир ↔ диск».
- ❌ `world.GetBlock` в горячем пути мешинга (кеш 3×3).
- ❌ `new`/LINQ в игровом цикле.
- ❌ `public` инвокеры событий (только `internal` + `InternalsVisibleTo`).
- ❌ `Logger { get; set; }` в `IMod` (только через `IModContext`).
- ❌ Зависимости Raylib/игры в `MyMinecraft.Modding`.
- ❌ Сохранять сырой `ushort[]` без палитры/`ResourceLocation`.

---

## 🎯 Где вы сейчас

У вас есть **работающий движок** и **правильная архитектура**, к которой Minecraft шёл годами через боль. Переписывание — это не «начинать заново», а **консолидация**. Каждый шаг из списка выше вы уже проходили — теперь проходите **осознанно**, понимая, **почему** именно так.

**Git-коммит после каждого шага.** Если через месяц застрянете — `git reset --hard` к последнему рабочему состоянию, и никто не «бросил проект».

Удачи. Вы — не «тупой болван». Вы — разработчик, который прошёл путь от «ничего не рисуется» до понимания архитектуры моддинга. Это дорогого стоит.
