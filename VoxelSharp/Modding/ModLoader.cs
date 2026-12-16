using System.Reflection;
using Serilog;
using VoxelSharp.API.Core;
using VoxelSharp.Assets;
using ApiVersion = VoxelSharp.API.Core.Version;
using ApiResourceLocation = VoxelSharp.API.Core.ResourceLocation;

namespace VoxelSharp.Modding;

internal static class ModLoader
{
    private const string ModsDirectory = "Mods";

    

    public static void LoadAll(List<(ApiResourceLocation id, string path)> textureList)
    {
        if (!Directory.Exists(ModsDirectory))
            Directory.CreateDirectory(ModsDirectory);
        
        var loadedMods = new List<(Manifest manifest, IMod mod, GameContext ctx)>();
        
        foreach (var modDirectory in Directory.GetDirectories(ModsDirectory))
        {
            var manifestPath = Path.Combine(modDirectory, "manifest.json");
            if (!File.Exists(manifestPath))
            {
                Log.Warning("[MOD LOADER]: В директории мода '{ModDirectory}' отсутствует manifest.json",
                    modDirectory);
                continue;
            }
            
            if (!ManifestReader.Read(manifestPath, out var manifest, out var exception))
            {
                Log.Error(exception, "[MOD LOADER]: Ошибка чтения manifest.json в папке мода '{ModDirectory}'",
                    modDirectory);
                continue;
            }
            if (manifest == null) continue;
            
            Log.Debug("Успешное прочтение manifest.json в папке мода {ModDirectory}", modDirectory);
            Log.Debug(
                "Mod Id - '{ModId}'\nMod Name - '{ModName}'\nMod Version - '{ModVersion}'\nMod Entrypoint - '{Entrypoint}'",
                manifest.Id, manifest.Name, manifest.Version, manifest.Entrypoint);

            if (!ApiVersion.TryParse(manifest.Version, out var modVersion))
            {
                Log.Error("[MOD LOADER]: Невалидная версия в manifest.json: '{Version}'", manifest.Version);
                continue;
            }
            
            Log.Debug("[MOD LOADER]: Версия мода валидна: '{Version}'", modVersion.ToString());


            var dlls = Directory.GetFiles(modDirectory, "*.dll");
            if (dlls.Length == 0)
            {
                Log.Debug("[MOD LOADER]: В папке мода '{Folder}' нет ни одной .dll", modDirectory);
                continue;
            }
            if (dlls.Length > 1)
            {
                Log.Warning("[MOD LOADER]: В папке мода '{Folder}' больше одной .dll. Пропуск мода", modDirectory);
                continue;
            }

            try
            {
                var asm = Assembly.LoadFrom(dlls[0]);
                
                var entryType = asm.GetType(manifest.Entrypoint);
                if (entryType == null)
                {
                    Log.Error("[MOD LOADER]: Не найден тип '{Type}' в '{Dll}' в папке мода '{Folder}'",
                        manifest.Entrypoint, dlls[0], modDirectory);
                    continue;
                }
                if (!typeof(IMod).IsAssignableFrom(entryType))
                {
                    Log.Error("[MOD LOADER]: Тип '{Type}' в '{Dll}' в папке мода '{Folder}' не реализует 'IMod'",
                        manifest.Entrypoint, dlls[0], modDirectory);
                    continue;
                }
                if (entryType.IsAbstract || entryType.IsInterface)
                {
                    Log.Error(
                        "[MOD LOADER]: Тип '{Type}' в '{Dll}' в папке мода '{Folder}' абстрактный или это интерфейс",
                        manifest.Entrypoint, dlls[0], modDirectory);
                    continue;
                }

                GameContext context = new(
                    new GameLogger(manifest.Id),
                    manifest.Id,
                    manifest.Name,
                    modVersion
                );
                
                var mod = (IMod)Activator.CreateInstance(entryType)!;
                mod.OnLoad(context);
                
                loadedMods.Add((manifest, mod, context));
                
                ResourceScanner.ScanForTextures($"{modDirectory}/assets/", textureList, manifest.Id);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "[MOD LOADER]: Ошибка загрузки '{Dll}' в папке мода '{Folder}'",  dlls[0], modDirectory);
            }
        }

        foreach (var (manifest, mod, ctx) in loadedMods)
        {
            if (mod is IModReady ready)
                ready.OnReady(ctx);
        }
    }
}