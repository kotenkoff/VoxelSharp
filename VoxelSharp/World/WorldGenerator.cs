using Tedd.FastNoise;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;

namespace VoxelSharp.World;

internal static class WorldGenerator
{
    private static NoiseGenerator _heightNoise = new() { NoiseType = NoiseType.OpenSimplex2 };
    private static NoiseGenerator _biomeNoise = new() { NoiseType = NoiseType.OpenSimplex2 };

    private static readonly int _seed = 1337;

    private const float HEIGHT_FREQ = 0.01f;
    private const float BIOME_FREQ = 0.015f;
    
    public static void GenerateFlat(Chunk chunk)
    {
        for (int z = 0; z < Chunk.SIZE_Z; z++)
        for (int x = 0; x < Chunk.SIZE_X; x++)
        {
            chunk.Set(z, 0, x, BlockRegistry.TryGetId(VanillaBlocks.BlockTest1, out var id) ?  id : (ushort)0);
        }
    }
    
    public static void GenerateTerrain(Chunk chunk)
    {
        // Кешируем ID
        ushort stoneId = IdOf(VanillaBlocks.BlockTest2);
        ushort dirtId = IdOf(VanillaBlocks.BlockDirty);
        ushort grassId = IdOf(VanillaBlocks.BlockTest1);
        ushort sandId = IdOf(VanillaBlocks.BlockSand);
        ushort snowId = IdOf(VanillaBlocks.BlockSnow);
        
        for (int z = 0; z < Chunk.SIZE_Z; z++)
        for (int x = 0; x < Chunk.SIZE_X; x++)
        {
            int wx = x + chunk.Pos.X * Chunk.SIZE_X;
            int wz = z + chunk.Pos.Z * Chunk.SIZE_Z;
            
            var biome = GetBiome(wx, wz);
            var p = BiomeParamsOf(biome);
            int height = GetHeight(wx, wz, p);

            for (int y = 0; y <= height; y++)
            {
                ushort id;
                if (y == height)
                    id = SurfaceBlock(biome, height, grassId, sandId, snowId, stoneId);
                else if (y >= height - 3)
                    id = SubsurfaceBlock(biome, dirtId, sandId, stoneId);
                else
                    id = stoneId;
                
                chunk.Set(x, y, z, id);
            }
        }

        // Деревья - только forest/plains, и только внутри (без кросс-чанка)
        PlaceTrees(chunk);
    }

    private static BiomeType GetBiome(int wx, int wz)
    {
        float v = _biomeNoise.GetNoise(wx * BIOME_FREQ, wz * BIOME_FREQ);
        return v switch
        {
            < -0.25f => BiomeType.Desert,
            < 0.05f => BiomeType.Plains,
            < 0.35f => BiomeType.Forest,
            _ => BiomeType.Mountains
        };
    }

    private static BiomeParams BiomeParamsOf(BiomeType b) => b switch
    {
        BiomeType.Desert => new(60, 4, VanillaBlocks.BlockSand, VanillaBlocks.BlockSand),
        BiomeType.Plains    => new(64, 10, VanillaBlocks.BlockTest1, VanillaBlocks.BlockDirty),
        BiomeType.Forest    => new(66, 14, VanillaBlocks.BlockTest1, VanillaBlocks.BlockDirty),
        BiomeType.Mountains => new(72, 28, VanillaBlocks.BlockTest2, VanillaBlocks.BlockTest2),
        _ => throw new ArgumentOutOfRangeException(nameof(b))
    };

    private static int GetHeight(int wx, int wz, BiomeParams p)
    {
        float n = _heightNoise.GetNoise(wx * HEIGHT_FREQ, wz * HEIGHT_FREQ);
        int h = p.BaseHeight + (int)(n * p.Amplitude);
        return Math.Clamp(h, 1, Chunk.SIZE_Y - 1);
    }

    private static ushort SurfaceBlock(BiomeType b, int height, ushort grass, ushort sandId, ushort snowId,
        ushort stoneId)
    {
        return b switch
        {
            BiomeType.Desert => sandId,
            BiomeType.Plains => grass,
            BiomeType.Forest => grass,
            BiomeType.Mountains => height > 92 ? snowId : height > 85 ? stoneId : grass,
            _ => grass
        };
    }
    
    private static ushort SubsurfaceBlock(BiomeType b, ushort dirt, ushort sand, ushort stone)
    {
        return b switch
        {
            BiomeType.Desert    => sand,
            BiomeType.Mountains => stone,
            _               => dirt
        };
    }

    private static void PlaceTrees(Chunk chunk)
    {
        ushort woodId = IdOf(VanillaBlocks.BlockWood);
        ushort leavesId = IdOf(VanillaBlocks.BlockLeaves);
        
        // Детерминированный Random на чанк — деревья одинаковые при перезагрузке
        var rng = new Random(Hash(chunk.Pos.X, chunk.Pos.Z, _seed));

        var placed = new List<(int x, int z)>();
        
        for (int z = 0; z < Chunk.SIZE_Z; z++)
        for (int x = 0; x < Chunk.SIZE_X; x++)
        {
            // Биом этого столбца
            int wx = x + chunk.Pos.X * Chunk.SIZE_X;
            int wz = z + chunk.Pos.Z * Chunk.SIZE_Z;
            var biome = GetBiome(wx, wz);
            
            // Шанс посадки - 1/120 для forest, 1/500 для plains, иначе 0
            int chance = biome switch
            {
                BiomeType.Forest => 120,
                BiomeType.Plains => 500,
                _ => 0
            };
            if (chance == 0 || rng.Next(chance) != 0) continue;
            
            // Дерево должно целиком влезть в чанк по X/Z (радиус листвы 2)
            if (x < 2 || x > Chunk.SIZE_X - 3) continue;
            if (z < 2 || z > Chunk.SIZE_Z - 3) continue;

            bool tooClose = false;
            foreach (var (px, pz) in placed)
            {
                if (Math.Abs(px - x) < 5 && Math.Abs(pz - z) < 5)
                {
                    tooClose = true;
                    break;
                }
            }
            if (tooClose) continue;
            
            placed.Add((x, z));
            
            // Найти высоту поверхности в этом столбце
            int height = 0;
            for (int y = Chunk.SIZE_Y - 1; y >= 0; y--)
            {
                if (chunk.Get(x, y, z) != 0)
                {
                    height = y;
                    break;
                }
            }

            if (height <= 0) continue;
            if (height + 8 >= Chunk.SIZE_Y) continue;   // Не влезает по Y

            int trunkH = rng.Next(4, 7);
            PlaceTree(chunk, x, height, z, trunkH, woodId, leavesId);
        }
    }

    private static void PlaceTree(Chunk c, int x, int groundY, int z, int trunkH, ushort woodId, ushort leavesId)
    {
        // Ствол
        for (int dy = 1; dy <= trunkH; dy++)
            c.Set(x, groundY + dy, z, woodId);
        
        // Листва: сфера радиусом 2, центр на верхушке
        int topY = groundY + trunkH;
        for (int dy = -2; dy <= 1; dy++)
        for (int dx = -2; dx <= 2; dx++)
        for (int dz = -2; dz <= 2; dz++)
        {
            // Ромбовидная сфера (как в майне)
            int dist = Math.Abs(dx) + Math.Abs(dy) + Math.Abs(dz);
            if (dist > 3) continue;

            int lx = x + dx, ly = topY + dy, lz = z + dz;

            // Только если воздуха — не ломаем ствол и соседние деревья
            if (c.Get(lx, ly, lz) == 0)
                c.Set(lx, ly, lz, leavesId);
        }
    }
    
    
    // Утилиты
    private static ushort IdOf(Identifier loc) =>
        BlockRegistry.TryGetId(loc, out var id) ? id : (ushort)0;
    
    // Детерминированный хеш
    private static int Hash(int x, int z, int seed)
    {
        unchecked
        {
            uint h = (uint)seed;
            h = h * 374761393u + (uint)x;
            h = h * 668265263u + (uint)z;
            h = (h ^ (h >> 13)) * 1274126177u;
            return (int)(h ^ (h >> 16));
        }
    }
}