using Raylib_cs;
using Serilog;
using VoxelSharp.API;

namespace VoxelSharp.Graphics;

internal static class TextureAtlas
{
    private static Dictionary<ResourceLocation, UvIndex> _byLoc = new();
    
    private static Material _material = Raylib.LoadMaterialDefault();
    public static Material Material => _material;
    private static Texture2D _texture;
    
    private static readonly ResourceLocation MissingFallback = ResourceLocation.Parse("vanilla:textures/missing.png");

    public static void Load(List<(ResourceLocation id, string path)> texturePaths, int maxWidth = 2048, int padding = 2)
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
                shelfHeight = padding;
            }
            
            entry.X = currentX;
            entry.Y = currentY;
            
            currentX += entry.Width + padding;
            shelfHeight += Math.Max(shelfHeight, entry.Height);
            atlasWidth = Math.Max(atlasWidth, currentX);
        }

        int atlasHeight = currentY + shelfHeight + padding;
        
        // Создаем полотно атласа в RAM
        Image atlasImage = Raylib.GenImageColor(atlasWidth, atlasHeight, Color.Blank);
        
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
            float u0 = (float)entry.X / atlasWidth;
            float u1 = (float)(entry.X + entry.Width) / atlasWidth;
            float v0 = (float)entry.Y / atlasHeight;
            float v1 = (float)(entry.Y + entry.Height) / atlasHeight;
            
            _byLoc[entry.Location] = new UvIndex(u0, u1, v0, v1);
            
            Raylib.UnloadImage(entry.Image);
        }
        
        // Загружаем в GPU и очищаем RAM
        _texture = Raylib.LoadTextureFromImage(atlasImage);
        Raylib.SetTextureFilter(_texture, TextureFilter.Point);
        
        Raylib.SetMaterialTexture(ref _material, MaterialMapIndex.Albedo,  _texture);
        
        Raylib.UnloadImage(atlasImage);
    }

    public static UvIndex GetUv(ResourceLocation id)
    {
        if (!_byLoc.TryGetValue(id, out var uv))
        {
            Log.Warning("[ATLAS]: Нет такой текстуры в атласе: '{Texture}'", id);
            return _byLoc[id];
        }
        return uv;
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