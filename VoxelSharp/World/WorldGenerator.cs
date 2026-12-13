using Serilog;
using VoxelSharp.API.Blocks;

namespace VoxelSharp.World;

internal static class WorldGenerator
{
    public static void GenerateFlat(Chunk chunk)
    {
        int count = 0;
        for (int z = 0; z < Chunk.SIZE; z++)
        for (int x = 0; x < Chunk.SIZE; x++)
        {
            if (!BlockRegistry.TryGetId(Vanilla.BlockTest1, out var id))
            {
                Log.Error("Нет такого блока: '{Block}'", Vanilla.BlockTest2.ToString());
                break;
            }
            chunk.Set(x, 0, z, id);
            count++;
        }
        Log.Information("[GEN]: Чанк {Pos}: {Count} блоков", chunk.Pos, count);
    }
    
    public static void GenerateTerrain(Chunk chunk)
    {
        throw new NotImplementedException();
    }
}