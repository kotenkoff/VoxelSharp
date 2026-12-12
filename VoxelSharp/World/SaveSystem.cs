using VoxelSharp.API;
using VoxelSharp.API.Blocks;

namespace VoxelSharp.World;

internal static class SaveSystem
{
    private const string SaveDir = "saves/world1";

    public static void SaveChunk(Chunk chunk)
    {
        Directory.CreateDirectory(SaveDir);
        string path = Path.Combine(SaveDir, $"chunk_{chunk.Pos.X}_{chunk.Pos.Z}.bin");

        HashSet<ushort> uniqueIds = [.. chunk.Blocks];
        uniqueIds.Remove(0);
        Dictionary<ResourceLocation, ushort> _byLoc = new();
        Dictionary<ushort, ResourceLocation> _byId = new();
        ushort next = 0;
        foreach (var id in uniqueIds)
        {
            var def = BlockRegistry.GetDefinition(id);
            _byId[id] = def.Name;
            _byLoc[def.Name] = next++;
        }

        using var fs = File.Create(path);
        using var bw = new BinaryWriter(fs);
        
        // Записываем количество ResourceLocation в заголовке файла
        bw.Write(_byLoc.Count);
        // Записываем сами ResourceLocation
        foreach (var rl in _byLoc.Keys)
            bw.Write(rl.ToString());
        // Записываем 
    }

    public static void SaveAll(World world)
    {
        foreach (var chunk in world.Chunks.Values)
            SaveChunk(chunk);
    }
}