# VoxelSharp

A voxel sandbox game with a modding API.

So far, the game only contains:
- Infinite Voxel World (chunks 16x128x16)
- Simple World Generation
- Simple Creative Menu
- Hotbar
- Modding API
- Simple Inventory UI
- Crafting UI
- Tools

But the game lacks:
- Sounds
- Mobs, Health
- Main Menu

## First Mod

1. Enter this in the terminal: `dotnet new classlib -n MyMod`
2. Add this to the project's `.csproj` file and make sure that TargetFramework is net10.0:
```xml
<ItemGroup>
    <Reference Include="VoxelSharp.API">
         <HintPath>path_to_dll</HintPath>
         <Private>false</Private>
    </Reference>
</ItemGroup>
```
HintPath - path to VoxelSharp.API.dll. If you built the project from the repository, it will be located in bin/Debug/net10.0; if you built it as a release, it will be next to the executable file.

3. Rename `Class1.cs` to `MyMod.cs` and insert this:
```csharp
using VoxelSharp.API.Core;
using VoxelSharp.API.Helpers;

namespace MyMod;

public class MyMod : IMod
{
    public void OnLoad(IModContext context)
    {
        context.Logger.Info("Hello, Voxel Sharp!");
        
        BlockItems.RegisterSimple(
            "mymod:ruby_block", 
            "mymod:textures/ruby_block.png");
    }
}
```
4. Create a `manifest.json` file with the following content:
```json
{
  "id": "mymod",
  "name": "My Mod",
  "version": "1.0.0",
  "entrypoint": "MyMod.MyMod"
}
```
5. Build project: `dotnet build -c Release`
6. Create a folder `MyMod` inside the Mods folder in the game's root directory, and copy `manifest.json` and `MyMod.dll` from bin/Release/net10.0 (only `MyMod.dll` and `manifest.json`). `Mods/` — located next to VoxelSharp.exe (typically `bin/Debug/net10.0/Mods/`). If it doesn't exist, create it. The game will also create it upon its first launch.
7. Put `ruby_block.png` in `Mods/MyMod/assets/textures/`
8. Launch the game. In the console you should see a line containing `[mymod]` and `Hello, Voxel Sharp!`.
9. Press `C` to open the creative menu — you should see `mymod:ruby_block` (with the ruby texture). Place it in the world.

## What exists
- IMod, IModReady, IModContext, ModEvents
- BlockRegistry, BlockDefinition, IBlockData
- ItemRegistry, ItemDefinition
- Inventory, Identifier
- DataRegistry
- RecipeRegistry, IRecipe


These are the current limitations. The API is under active development — if you need something, open an issue.

## Examples
You can see other examples here: https://github.com/kotenkoff/VoxelSharp/tree/main/samples/.

## API Documentation
[Русская версия](https://github.com/kotenkoff/VoxelSharp/tree/main/docs/ru/main.md) | [English version](https://github.com/kotenkoff/VoxelSharp/tree/main/docs/en/main.md)

## Where to get VoxelSharp
Clone the repo: `git clone https://github.com/kotenkoff/VoxelSharp.git`.
Build: `dotnet build.`
Run: `dotnet run --project VoxelSharp` (or the executable in VoxelSharp/bin/Debug/net10.0/).


## Potential issues
- The block appears in the menu, but it's pink — this means the texture wasn’t found; check the `assets/textures/` path.