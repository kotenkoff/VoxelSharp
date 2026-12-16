using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace VoxelSharp.Modding;

internal static class ManifestReader
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive =  true };
    
    public static bool Read(string manifestPath, out Manifest? manifest, out Exception? exception)
    {
        manifest = null;
        exception = null;
        
        try
        {
            var json =  File.ReadAllText(manifestPath);
            manifest = JsonSerializer.Deserialize<Manifest>(json, Options);
        }
        catch (Exception e)
        {
            exception = e;
        }
        
        return manifest != null;
    }
}

internal class Manifest
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Version { get; set; } = null!;
    public string Entrypoint { get; set; } = null!;
}