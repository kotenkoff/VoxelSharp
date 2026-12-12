using Raylib_cs;
using VoxelSharp.API;

namespace VoxelSharp.Graphics;

internal static class TextureAtlas
{
    private static Dictionary<ResourceLocation, UvIndex> _byLoc = new();
    
    private static Material _material;
    public static Material Material => _material;
    private static Texture2D _texture;

    public static void Load(List<(ResourceLocation id, string path)> entries)
    {
        _byLoc.Clear();
        throw new NotImplementedException();
    }

    public static UvIndex GetUv(ResourceLocation id)
    {
        throw new NotImplementedException();
    }
    
    public static void Unload()
    {
        Raylib.UnloadMaterial(_material);
        Raylib.UnloadTexture(_texture);
    }
}

internal readonly record struct UvIndex(float U0, float U1, float V0, float V1);