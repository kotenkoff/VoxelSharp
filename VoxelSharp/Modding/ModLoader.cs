using System.Reflection;
using Serilog;

using ApiVersion = VoxelSharp.API.Core.Version;

namespace VoxelSharp.Modding;

internal static class ModLoader
{
    private const string ModsDirectory = "Mods";

    public static void LoadAll()
    {
        if (!Directory.Exists(ModsDirectory))
            Directory.CreateDirectory(ModsDirectory);
        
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

            if (!ApiVersion.TryParse(manifest.Version, out var v))
            {
                Log.Error("[MOD LOADER]: Невалидная версия в manifest.json: '{Version}'", manifest.Version);
                continue;
            }
            
            Log.Debug("[MOD LOADER]: Версия мода валидна: '{Version}'", v.ToString());


            foreach (var file in Directory.GetFiles(modDirectory, "*.dll"))
            {
                try
                {
                }
                catch (Exception e)
                {
                    Log.Error(e, "[MOD LOADER]: Ошибка загрузки мода: '{File}'", Path.GetFileName(file));
                }
            }
        }
    }
}