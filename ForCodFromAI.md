# 📘 VoxelSharp: справочник для кодинга

Всё нужное. Без объяснений «почему» — только «что писать».

---

## 1. Структура решения

```
VoxelSharp.sln
├── VoxelSharp/                    # exe
│   ├── Program.cs
│   ├── Core/
│   ├── World/
│   ├── Graphics/
│   ├── Player/
│   ├── Modding/
│   │   ├── ModLoader.cs
│   │   ├── ModContext.cs
│   │   ├── GameModLogger.cs
│   │   ├── ResourceScanner.cs
│   │   └── ManifestReader.cs
│   └── Resources/
├── VoxelSharp.API/                # classlib, БЕЗ зависимостей
│   ├── Core/
│   ├── Blocks/
│   ├── Modding/
│   ├── Events/
│   └── Properties/AssemblyInfo.cs
└── VoxelSharp.ExampleMod/         # classlib, тестовый мод
```

**Правило:** `VoxelSharp.API` **никогда** не ссылается на `VoxelSharp`, `Raylib-cs`, `Serilog`, `System.Drawing`, `System.IO` (для ассетов).

---

## 2. `VoxelSharp.API` — точные типы

### `Properties/AssemblyInfo.cs`

```csharp
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("VoxelSharp")]
```

### `Core/ResourceLocation.cs`

```csharp
namespace VoxelSharp.API.Core;

public readonly struct ResourceLocation : IEquatable<ResourceLocation>
{
    public string Namespace { get; }
    public string Path { get; }

    public bool IsVanilla => Namespace == "vanilla";

    public static ResourceLocation Parse(string input);
    public static ResourceLocation Parse(string input, string defaultNamespace);

    public override string ToString();          // "namespace:path"
    public bool Equals(ResourceLocation other);
    public override bool Equals(object? obj);
    public override int GetHashCode();

    public static bool operator ==(ResourceLocation a, ResourceLocation b);
    public static bool operator !=(ResourceLocation a, ResourceLocation b);
}
```

**Парсинг:** `[a-z0-9_-]+:[a-z0-9_-./]+`. Одно `:` (первое). Нет `..`, нет `/` по краям. Кеш `ConcurrentDictionary<string, ResourceLocation>` внутри. Без `:` — default namespace.

### `Core/BlockPos.cs`

```csharp
namespace VoxelSharp.API.Core;

public readonly record struct BlockPos(int X, int Y, int Z);
```

### `Core/IModLogger.cs`

```csharp
namespace VoxelSharp.API.Core;

public interface IModLogger
{
    void Info(string message);
    void Warn(string message);
    void Error(string message);
    void Error(string message, Exception exception);
}
```

### `Blocks/TexturesIds.cs`

```csharp
using VoxelSharp.API.Core;

namespace VoxelSharp.API.Blocks;

public readonly struct TexturesIds
{
    public ResourceLocation Top { get; }
    public ResourceLocation Bottom { get; }
    public ResourceLocation Side { get; }

    public static TexturesIds Uniform(ResourceLocation all);
    public static TexturesIds Sides(ResourceLocation top, ResourceLocation bottom, ResourceLocation side);
}
```

### `Blocks/BlockDefinition.cs`

```csharp
using VoxelSharp.API.Core;

namespace VoxelSharp.API.Blocks;

public sealed class BlockDefinition
{
    public ResourceLocation Name { get; }
    public TexturesIds Textures { get; }
    public float Hardness { get; }
    public bool IsSolid { get; }
    public int LightLevel { get; }

    public BlockDefinition(
        ResourceLocation name,
        TexturesIds textures,
        float hardness = 1.0f,
        bool isSolid = true,
        int lightLevel = 0);
}
```

### `Blocks/BlockRegistry.cs`

```csharp
using VoxelSharp.API.Core;

namespace VoxelSharp.API.Blocks;

public static class BlockRegistry
{
    // Базовые
    public static void Register(BlockDefinition def);
    public static void RegisterSimple(string id, string texture);
    public static void RegisterSided(string id, string top, string bottom, string side);

    // Получение
    public static BlockDefinition GetDefinition(ResourceLocation id);
    public static BlockDefinition GetDefinition(ushort ushortId);
    public static ushort GetId(ResourceLocation id);
    public static bool TryGetId(ResourceLocation id, out ushort ushortId);
    public static bool IsRegistered(ResourceLocation id);
}
```

**`Register` бросает `InvalidOperationException` при дубликате `Name`.** `GetId`/`GetDefinition` бросают, если не найден. `TryGetId` возвращает `false`.

### `Blocks/Vanilla.cs`

```csharp
using VoxelSharp.API.Core;

namespace VoxelSharp.API.Blocks;

public static class Vanilla
{
    public static readonly ResourceLocation Air;
    public static readonly ResourceLocation Stone;
    public static readonly ResourceLocation Dirt;
    public static readonly ResourceLocation Grass;
    public static readonly ResourceLocation Bedrock;
    // ... все базовые блоки
}
```

**Только `ResourceLocation`.** Никаких `BlockDefinition`.

### `Modding/IMod.cs`

```csharp
namespace VoxelSharp.API.Modding;

public interface IMod
{
    void OnLoad(IModContext context);
}
```

### `Modding/IModReady.cs`

```csharp
namespace VoxelSharp.API.Modding;

public interface IModReady
{
    void OnReady(IModContext context);
}
```

### `Modding/IModContext.cs`

```csharp
using VoxelSharp.API.Core;

namespace VoxelSharp.API.Modding;

public interface IModContext
{
    IModLogger Logger { get; }
    string ModId { get; }
    string ModName { get; }
    Version ModVersion { get; }
    string ModDirectory { get; }
    // Расширять здесь: Events, Config, Random
}
```

### `Modding/ModServices.cs`

```csharp
namespace VoxelSharp.API.Modding;

public static class ModServices
{
    public static void Register<T>(T service) where T : class;
    public static bool TryGet<T>(out T service) where T : class;
    public static void Unregister<T>() where T : class;
}
```

**`Register` бросает `InvalidOperationException` при дубликате `T`.**

### `Events/BlockBrokenArgs.cs`

```csharp
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;

namespace VoxelSharp.API.Events;

public sealed class BlockBrokenArgs
{
    public BlockPos Position { get; }
    public ResourceLocation BlockId { get; }
    public BlockDefinition Block { get; }
    public bool Cancel { get; set; }
    public bool Handled { get; set; }

    public BlockBrokenArgs(BlockPos position, BlockDefinition block);
}
```

### `Events/BlockPlacedArgs.cs`

```csharp
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;

namespace VoxelSharp.API.Events;

public sealed class BlockPlacedArgs
{
    public BlockPos Position { get; }
    public BlockDefinition Block { get; }
    public bool Cancel { get; set; }

    public BlockPlacedArgs(BlockPos position, BlockDefinition block);
}
```

### `Events/ModEvents.cs`

```csharp
using VoxelSharp.API.Events;

namespace VoxelSharp.API.Events;

public static class ModEvents
{
    public static event Action<BlockBrokenArgs>? BlockBroken;
    public static event Action<BlockPlacedArgs>? BlockPlaced;

    internal static void InvokeBlockBroken(BlockBrokenArgs args);
    internal static void InvokeBlockPlaced(BlockPlacedArgs args);
}
```

**Инвокеры — `internal`.** События — `public`. Моддер **не может** вызвать `Invoke`.

---

## 3. `VoxelSharp` (игра) — часть моддинга

### `Modding/GameModLogger.cs`

```csharp
using Serilog;
using VoxelSharp.API.Core;

namespace VoxelSharp.Modding;

internal sealed class GameModLogger : IModLogger
{
    private readonly string _modId;
    public GameModLogger(string modId) => _modId = modId;

    public void Info(string message)  => Log.Information("[{ModId}] {Message}", _modId, message);
    public void Warn(string message)  => Log.Warning("[{ModId}] {Message}", _modId, message);
    public void Error(string message) => Log.Error("[{ModId}] {Message}", _modId, message);
    public void Error(string message, Exception ex)
        => Log.Error(ex, "[{ModId}] {Message}", _modId, message);
}
```

### `Modding/ModContext.cs`

```csharp
using VoxelSharp.API.Modding;
using VoxelSharp.API.Core;

namespace VoxelSharp.Modding;

internal sealed class ModContext : IModContext
{
    public IModLogger Logger { get; }
    public string ModId { get; }
    public string ModName { get; }
    public Version ModVersion { get; }
    public string ModDirectory { get; }

    public ModContext(ModManifest manifest, string directory)
    {
        ModId = manifest.Id;
        ModName = manifest.Name;
        ModVersion = manifest.Version;
        ModDirectory = directory;
        Logger = new GameModLogger(manifest.Id);
    }
}
```

### `Modding/ModManifest.cs` — модель манифеста

```csharp
namespace VoxelSharp.Modding;

internal sealed class ModManifest
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Version { get; set; } = "1.0.0";
    public string? Author { get; set; }
    public string? Description { get; set; }
    public string Entrypoint { get; set; } = "";
    public string? GameVersion { get; set; }
    public Dictionary<string, string>? Dependencies { get; set; }
    public Dictionary<string, string>? OptionalDependencies { get; set; }
    public List<string>? LoadAfter { get; set; }
    public List<string>? LoadBefore { get; set; }

    public Version ParsedVersion => Version.Parse(Version);
}
```

### `Modding/ManifestReader.cs`

```csharp
namespace VoxelSharp.Modding;

internal static class ManifestReader
{
    // Читает manifest.json, валидирует, возвращает ModManifest или null + лог
    public static ModManifest? Read(string manifestPath);
}
```

**Валидация:** JSON парсится, `id` по `[a-z0-9_-]+`, `id != "vanilla"`, `version` — SemVer, `entrypoint` непустой.

### `Modding/ModLoader.cs` — контракт

```csharp
namespace VoxelSharp.Modding;

internal static class ModLoader
{
    // Возвращает количество успешно загруженных модов
    public static int LoadAll(string modsDirectory);
}
```

**Внутри `LoadAll`:**
1. Найти `modsDirectory/*/manifest.json`.
2. Прочитать все манифесты (`ManifestReader.Read`). Невалидные — пропустить с логом.
3. Проверить дубликаты `id` → отклонить **все** с этим `id`.
4. Построить граф зависимостей (`Dependencies`, `LoadAfter`).
5. Топосорт. Цикл → отклонить всех участников.
6. Сканировать ассеты (`ResourceScanner`) → собрать атлас.
7. Загрузить моды в порядке топосорта:
   - `Assembly.LoadFrom(dllPath)`.
   - `assembly.GetType(manifest.Entrypoint)` → `null` → отклонить.
   - `Activator.CreateInstance` → не `IMod` → отклонить.
   - `mod.OnLoad(ctx)` в `try/catch` → ошибка → отклонить, продолжить.
8. Второй проход: `if (mod is IModReady ready) ready.OnReady(ctx)` в `try/catch`.

### `Modding/ResourceScanner.cs` — контракт

```csharp
namespace VoxelSharp.Modding;

internal static class ResourceScanner
{
    // Возвращает пары (logicalId, physicalPath)
    public static List<(ResourceLocation Id, string Path)> Scan(
        string resourcesDir,   // "Resources/assets"
        string modsDir);       // "Mods"
}
```

**Логика:**
- `resourcesDir/**/*.png` → `"vanilla:<path-от-assets>"`.
- `modsDir/<Mod>/assets/**/*.png` → `"<modid>:<path-от-assets>"` (`modid` = имя папки, lower).
- Дубликат `logicalId` — warning, первый побеждает.

### `Program.cs` — стартовая последовательность

```csharp
static void Main()
{
    Directory.SetCurrentDirectory(AppContext.BaseDirectory);
    Directory.CreateDirectory("Mods");
    Directory.CreateDirectory("saves");

    // 1. Serilog
    Log.Logger = new LoggerConfiguration()
        .MinimumLevel.Debug()
        .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
        .CreateLogger();

    // 2. Raylib
    Raylib.SetTraceLogLevel(TraceLogLevel.Warning);
    Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint);
    Raylib.InitWindow(1280, 720, "VoxelSharp");

    // 3. Ванильные блоки (ДО модов)
    VanillaBlocks.RegisterAll();

    // 4. Загрузка модов (внутри: манифесты → топосорт → атлас → OnLoad → OnReady)
    ModLoader.LoadAll("Mods");

    // 5. Игровой цикл
    var game = new Game();
    game.Run();

    // 6. Выход
    Raylib.CloseWindow();
    Log.CloseAndFlush();
}
```

---

## 4. `manifest.json` — минимум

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

**Обязательные поля:** `id`, `name`, `version`, `entrypoint`.

**`id`:** `[a-z0-9_-]+`, не `vanilla`, уникален среди загруженных.

**`version`:** SemVer (`1.0.0`, `1.2.3-beta`).

**`entrypoint`:** `Namespace.ClassName`, класс реализует `IMod`.

**`dependencies`:** `{ "othermod": "^1.0.0" }` — hard, не грузится без.

**`optionalDependencies`:** `{ "foodmod": ">=1.5.0" }` — soft, грузится без, но `TryGet` в `OnReady`.

**`loadAfter`/`loadBefore`:** `["othermod"]` — порядок, без версий.

**SemVer-диапазоны:** `^1.2.3` = `>=1.2.3 <2.0.0`; `~1.2.3` = `>=1.2.3 <1.3.0`; `>=1.0.0 <2.0.0`.

---

## 5. Пример мода — точный скелет

### `manifest.json` → `Mods/RubyMod/manifest.json`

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
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Events;
using VoxelSharp.API.Modding;

namespace RubyMod;

public sealed class RubyModMain : IMod, IModReady
{
    public void OnLoad(IModContext ctx)
    {
        ctx.Logger.Info($"Загрузка {ctx.ModName} v{ctx.ModVersion}");

        BlockRegistry.RegisterSimple(
            "rubymod:ruby_block",
            "rubymod:textures/blocks/ruby_block");

        BlockRegistry.RegisterSimple(
            "rubymod:ruby_ore",
            "rubymod:textures/blocks/ruby_ore");
    }

    public void OnReady(IModContext ctx)
    {
        ModEvents.BlockBroken += OnBlockBroken;

        if (ModServices.TryGet<IFoodAPI>(out var food))
            ctx.Logger.Info("FoodMod найден");
        else
            ctx.Logger.Info("FoodMod не найден");
    }

    private void OnBlockBroken(BlockBrokenArgs args)
    {
        if (args.BlockId == ResourceLocation.Parse("rubymod:ruby_ore"))
        {
            // реакция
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

### Установка

```
Mods/RubyMod/
├── manifest.json
├── RubyMod.dll          (из bin/Release/net10.0/)
└── assets/
    └── textures/
        └── blocks/
            ├── ruby_block.png
            └── ruby_ore.png
```

---

## 6. Порядок загрузки модов (жёсткий)

```
1. SetCurrentDirectory(BaseDirectory)
2. Serilog init
3. Raylib init
4. VanillaBlocks.RegisterAll()          ← ванильные блоки ПЕРВЫМИ
5. ModLoader.LoadAll("Mods"):
   5.1. Сканировать все Mods/*/manifest.json
   5.2. Валидировать каждый манифест (id, version, entrypoint)
   5.3. Дубликаты id → отклонить всех
   5.4. Граф зависимостей (Dependencies + LoadAfter)
   5.5. Топосорт, цикл → отклонить участников
   5.6. ResourceScanner.Scan() → все PNG
   5.7. TextureAtlas.Build(scannedFiles)
   5.8. Для каждого мода (в порядке сортировки):
         - Assembly.LoadFrom(dll)
         - GetType(entrypoint)
         - Activator.CreateInstance → is IMod
         - mod.OnLoad(new ModContext(...)) in try/catch
   5.9. Второй проход:
         - if (mod is IModReady ready) ready.OnReady(ctx) in try/catch
6. Игровой цикл
```

**Правила:**
- Один сломанный мод → `catch` → лог → отклонить → **продолжить** с остальными.
- `OnLoad` **не** должен бросать в идеале. Если бросает — мод не загружен, но игра жива.
- `OnReady` не должен падать, если мод корректно написан. Если падает — тот же `catch`.

---

## 7. Чек-лист `VoxelSharp.API`

- [ ] Нет `using Raylib_cs`, `using Serilog`, `using VoxelSharp` (игры).
- [ ] Нет `Console.WriteLine`.
- [ ] Нет `File.*`, `Directory.*`.
- [ ] `[assembly: InternalsVisibleTo("VoxelSharp")]` в `AssemblyInfo.cs`.
- [ ] Все инвокеры (`InvokeBlockBroken`, `InvokeBlockPlaced`) — `internal`.
- [ ] Все события — `public event`.
- [ ] `Register`/`GetId` бросают `InvalidOperationException` при дубликате/не найден.
- [ ] `TryGetId`/`TryGet` возвращают `bool`, не бросают.
- [ ] `IModContext` — интерфейс, реализация в игре.
- [ ] `IMod` — только `OnLoad`. `IModReady` — отдельный.
- [ ] `IMod` **не** имеет `Name`/`Author` — они в манифесте.
- [ ] `BlockDefinition` — `class`, `ResourceLocation` для текстур.
- [ ] `TexturesIds` — `struct`, `Uniform`/`Sides` фабрики.
- [ ] `ResourceLocation` — `readonly struct`, кеш, `==`/`!=`.
- [ ] `Vanilla` — только `ResourceLocation` константы.

---

## 8. Минимальный «Hello Block» — что должно заработать

1. `dotnet build VoxelSharp` — собирается без ошибок.
2. `dotnet build VoxelSharp.ExampleMod -c Release` — собирается.
3. Скопировать `ExampleMod/bin/Release/net10.0/ExampleMod.dll` + `manifest.json` + `assets/` в `VoxelSharp/bin/Debug/net10.0/Mods/ExampleMod/`.
4. `dotnet run --project VoxelSharp` — в консоли `[examplemod] [INF] Загрузка ...`.
5. В игре: блок `examplemod:ruby_block` доступен (через `BlockRegistry.GetDefinition` или в хотбаре, если добавите).

Если это работает — **API готов**, дальше только контент.

---

Это **всё**. Дальше — сесть и писать. Каждый файл — по 20–100 строк. Начните с `VoxelSharp.API`: `ResourceLocation` → `BlockPos` → `IModLogger` → `TexturesIds` → `BlockDefinition` → `BlockRegistry` → `Vanilla` → `IMod`/`IModReady`/`IModContext` → `ModServices` → `Events/*`. Потом `VoxelSharp`: `ModManifest` → `ManifestReader` → `GameModLogger` → `ModContext` → `ResourceScanner` → `ModLoader` → `Program.Main`.

После каждого файла — `dotnet build`. Не переходите к следующему, пока предыдущий не компилируется. Это **единственное** правило, которое спасёт вас от «ничего не работает, не понимаю почему».
