using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.World;
using VoxelSharp.Vanilla.Blocks;

namespace VoxelSharp.Vanilla.World;

public class VanillaTerrainGenerator : ITerrainGenerator
{
    private const float HeightFreq = 0.01f;
    private const float BiomeFreq = 0.015f;
    
    public void Generate(ITerrainContext ctx)
    {
        // Кешируем ID
        var stoneId = IdOf(VanillaBlocks.BlockTest2);
        var dirtId = IdOf(VanillaBlocks.BlockDirty);
        var grassId = IdOf(VanillaBlocks.BlockTest1);
        var sandId = IdOf(VanillaBlocks.BlockSand);
        var snowId = IdOf(VanillaBlocks.BlockSnow);

        for (int z = 0; z < ctx.ChunkSizeZ; z++)
        for (int x = 0; x < ctx.ChunkSizeX; x++)
        {
            int wx = x + ctx.ChunkPosX * ctx.ChunkSizeX;
            int wz = z + ctx.ChunkPosZ * ctx.ChunkSizeZ;

            var biome = GetBiome(wx, wz, ctx);
            var p = BiomeParamsOf(biome);
            int height = GetHeight(wx, wz, p, ctx);

            for (int y = 0; y <= height; y++)
            {
                ushort id;
                if (y == height)
                    id = SurfaceBlock(biome, height, grassId, sandId, snowId, stoneId);
                else if (y >= height - 3)
                    id = SubsurfaceBlock(biome, dirtId, sandId, stoneId);
                else
                    id = stoneId;

                ctx.SetBlock(x, y, z, id);
            }
        }
        
        PlaceTrees(ctx);
    }


    private static BiomeType GetBiome(int wx, int wz, ITerrainContext ctx)
    {
        float v = ctx.BiomeNoise.GetNoise(wx * BiomeFreq, wz * BiomeFreq);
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
    
    private static int GetHeight(int wx, int wz, BiomeParams p, ITerrainContext ctx)
    {
        float n = ctx.HeightNoise.GetNoise(wx * HeightFreq, wz * HeightFreq);
        int h = p.BaseHeight + (int)(n * p.Amplitude);
        return Math.Clamp(h, 1, ctx.ChunkSizeY - 1);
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
    
    
    private static void PlaceTrees(ITerrainContext ctx)
    {
        ushort woodId = IdOf(VanillaBlocks.BlockWood);
        ushort leavesId = IdOf(VanillaBlocks.BlockLeaves);
        
        // Детерминированный Random на чанк — деревья одинаковые при перезагрузке
        var rng = new Random(Hash(ctx.ChunkPosX, ctx.ChunkPosZ, ctx.Seed));

        var placed = new List<(int x, int z)>();
        
        for (int z = 0; z < ctx.ChunkSizeZ; z++)
        for (int x = 0; x < ctx.ChunkSizeX; x++)
        {
            // Биом этого столбца
            int wx = x + ctx.ChunkPosX * ctx.ChunkSizeX;
            int wz = z + ctx.ChunkPosZ * ctx.ChunkSizeZ;
            var biome = GetBiome(wx, wz, ctx);
            
            // Шанс посадки - 1/120 для forest, 1/500 для plains, иначе 0
            int chance = biome switch
            {
                BiomeType.Forest => 120,
                BiomeType.Plains => 500,
                _ => 0
            };
            if (chance == 0 || rng.Next(chance) != 0) continue;
            
            // Дерево должно целиком влезть в чанк по X/Z (радиус листвы 2)
            if (x < 2 || x > ctx.ChunkSizeX - 3) continue;
            if (z < 2 || z > ctx.ChunkSizeZ - 3) continue;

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
            for (int y = ctx.ChunkSizeY - 1; y >= 0; y--)
            {
                if (ctx.GetBlock(x, y, z) != 0)
                {
                    height = y;
                    break;
                }
            }

            if (height <= 0) continue;
            if (height + 8 >= ctx.ChunkSizeY) continue;   // Не влезает по Y

            int trunkH = rng.Next(4, 7);
            PlaceTree(ctx, x, height, z, trunkH, woodId, leavesId);
        }
    }

    private static void PlaceTree(ITerrainContext ctx, int x, int groundY, int z, int trunkH, ushort woodId, ushort leavesId)
    {
        // Ствол
        for (int dy = 1; dy <= trunkH; dy++)
            ctx.SetBlock(x, groundY + dy, z, woodId);
        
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
            if (ctx.GetBlock(lx, ly, lz) == 0)
                ctx.SetBlock(lx, ly, lz, leavesId);
        }
    }
    
    
    private static ushort IdOf(Identifier loc) =>
        BlockRegistry.TryGetId(loc, out var id) ? id : BlockRegistry.BlockAirId;
    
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