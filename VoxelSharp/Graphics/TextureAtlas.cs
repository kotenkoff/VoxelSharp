using Raylib_cs;
using Serilog;
using VoxelSharp.API;
using VoxelSharp.API.Core;

namespace VoxelSharp.Graphics;

internal static class TextureAtlas
{
    private static Dictionary<ResourceLocation, UvIndex> _byLoc = new();
    
    private static Material _material = Raylib.LoadMaterialDefault();
    public static ref readonly Material Material => ref _material;
    
    private static Texture2D _texture;
    public static ref readonly Texture2D Texture => ref _texture;

    private static int _atlasWidth, _atlasHeight;
    
    private static readonly ResourceLocation MissingFallback = ResourceLocation.Parse("vanilla:textures/missing.png");

    public static void Load(List<(ResourceLocation id, string path)> texturePaths, int maxWidth = 2048, int padding = 8)
    {
        _byLoc.Clear();
        var entries = new List<TextureEntity>();
        
        
        // missing текстура
        Image missingTex = Raylib.GenImageChecked(16, 16, 8, 8, Color.Magenta, Color.Black);
        entries.Add(new TextureEntity() { Path = string.Empty, Image = missingTex, Location = MissingFallback});
        
        // Загружаем изображения
        foreach (var path in texturePaths)
        {
            Image img = Raylib.LoadImage(path.path);
            Raylib.ImageFormat(ref img, PixelFormat.UncompressedR8G8B8A8);
            entries.Add(new TextureEntity() { Path = path.path, Image = img, Location = path.id});
        }
        
        if (entries.Count <= 1)
            throw new ArgumentException("[ATLAS]: Список путей пуст");
        
        // Сортируем по убыванию высоты
        entries = entries.OrderByDescending(e => e.Height).ToList();
        
        // Полочный алгоритм размещения
        int currentX = padding;
        int currentY = padding;
        int shelfHeight = 0;
        int atlasWidth = 0;

        foreach (var entry in entries)
        {
            if (entry.Width + padding * 2 > maxWidth)
                throw new Exception(
                    $"[ATLAS]: Текстура '{entry.Path}' шире максимальной ширины атласа ({maxWidth}px).");

            if (currentX + entry.Width + padding > maxWidth)
            {
                currentX = padding;
                currentY += shelfHeight + padding;
                shelfHeight = 0;
            }
            
            entry.X = currentX;
            entry.Y = currentY;
            
            currentX += entry.Width + padding;
            shelfHeight = Math.Max(shelfHeight, entry.Height);
            atlasWidth = Math.Max(atlasWidth, currentX);
        }

        int atlasHeight = currentY + shelfHeight + padding;
        
        // Создаем полотно атласа в RAM
        Image atlasImage = Raylib.GenImageColor(atlasWidth, atlasHeight, Color.Black);
        
        // Копируем пиксели и рассчитываем UV
        foreach (var entry in entries)
        {
            Raylib.ImageDraw(
                ref atlasImage,
                entry.Image,
                new Rectangle(0, 0, entry.Width, entry.Height),
                new Rectangle(entry.X, entry.Y, entry.Width, entry.Height),
                Color.White
            );
            
            // Расчет UV в диапазоне [0..1]
            float halfU = 0.5f / atlasWidth;
            float halfV = 0.5f / atlasHeight;
            float u0 = (entry.X + 0.5f) / atlasWidth;      // центр первого texel'а
            float u1 = (entry.X + entry.Width - 0.5f) / atlasWidth;  // центр последнего
            float v0 = (entry.Y + 0.5f) / atlasHeight;
            float v1 = (entry.Y + entry.Height - 0.5f) / atlasHeight;
            
            _byLoc[entry.Location] = new UvIndex(u0, u1, v0, v1);
            
            Raylib.UnloadImage(entry.Image);
        }
        
        // Загружаем в GPU и очищаем RAM
        _texture = Raylib.LoadTextureFromImage(atlasImage);
        
        //Raylib.GenTextureMipmaps(ref _texture);
        Raylib.SetTextureFilter(_texture, TextureFilter.Anisotropic4X);
        
        Raylib.SetMaterialTexture(ref _material, MaterialMapIndex.Albedo,  _texture);
        
        Raylib.UnloadImage(atlasImage);
        
        _atlasWidth = atlasWidth;
        _atlasHeight = atlasHeight;
    }

    public static UvIndex GetUv(ResourceLocation id)
    {
        if (_byLoc.TryGetValue(id, out var uv)) return uv;
        Log.Warning("[ATLAS]: Нет такой текстуры в атласе: '{Texture}'", id);
        return _byLoc[MissingFallback];
    }

    public static Rectangle GetPixelRectangle(ResourceLocation id)
    {
        var uv = GetUv(id);
        return new Rectangle(uv.U0 * _atlasWidth,  uv.V0 * _atlasHeight, (uv.U1 - uv.U0) * _atlasWidth, (uv.V1 - uv.V0) * _atlasHeight);
    }
    
    
    
    public static void Unload()
    {
        Raylib.UnloadMaterial(_material);
        Raylib.UnloadTexture(_texture);
    }


    private class TextureEntity
    {
        public required string Path { get; init; }
        public ResourceLocation Location { get; init; }
        public Image Image { get; init; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Width => Image.Width;
        public int Height => Image.Height;
    }
}

internal readonly record struct UvIndex(float U0, float U1, float V0, float V1);