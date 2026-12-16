using Serilog;
using VoxelSharp.API;
using VoxelSharp.API.Core;

namespace VoxelSharp.Assets;

internal static class ResourceScanner
{
    /// <summary></summary>
    /// <param name="root">Корень поиска текстур.</param>
    /// <param name="list"></param>
    /// <param name="resLocNamespace">Namespace для ResourceLocation текстуры. Путь получается обрезанием пути к текстуре к root.</param>
    /// <param name="pattern"></param>
    public static void ScanForTextures(string root, List<(ResourceLocation id, string path)> list, string resLocNamespace, string pattern = "*.png")
    {
        try
        {
            if (!Directory.Exists(root))
                return;

            foreach (var file in Directory.GetFiles(root, pattern, SearchOption.AllDirectories))
            {
                list.Add((ResourceLocation.Parse(Path.GetRelativePath(root, file), resLocNamespace), file));
            }
        }
        catch (Exception e)
        {
            Log.Error(e, "[Resource Scanner]: Ошибка при скане текстур в папке '{Directory}':",  root);
        }
    }
}