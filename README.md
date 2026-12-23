# VoxelSharp

A voxel sandbox game with a modding API that doesn't hurt.


At the moment, the game only contains:
- Voxel world (chunks 16x128x16)
- Simple world generation
- Blocks and Items
- Player Physics
- Blocks with data
- Modding
- Save System

But for now, it lacks:
- Craft
- Tools
- Mobs, health, damage
- Sounds
- Multiplayer
- Inventory UI (WIP)


## Quick start (first mod)
1. Create C# classlib project
2. Create a `manifest.json` in the project root with the following content:
```json
{
  "id": "hellomod",
  "name": "Hello Mod",
  "version": "1.0.0",
  "author": "You",
  "entrypoint": "HelloMod.HelloModMain"
}
```
3. Create a `HelloModMain.cs` with the following content:
```csharp
public class HelloModMain : IMod
{
    public void OnLoad(IModContext context)
    {
        context.Logger.Info("Hello from a mod!");
        BlockItems.RegisterSimple(
            "hellomod:hello_block",
            "hellomod:textures/hello_block.png");
    }
}
```