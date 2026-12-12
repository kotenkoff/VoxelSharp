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
        // Записываем id блоков относительно _byLoc
        foreach (var (globalId, loc) in _byId)
            bw.Write(_byLoc[loc]);
    }

    public static bool TryLoadChunk(Chunk chunk)
    {
        string path = Path.Combine(SaveDir, $"chunk_{chunk.Pos.X}_{chunk.Pos.Z}.bin");
        if (!File.Exists(path)) return false;
        
        using var fs = File.OpenRead(path);
        using var br = new BinaryReader(fs);
        
        // Читаем количество ResourceLocation
        ushort locsCount = br.ReadUInt16();
        // Читаем сами ResourceLocation
        ResourceLocation[] locs = new ResourceLocation[locsCount];
        for (int i = 0; i < locsCount && br.BaseStream.Position < br.BaseStream.Length; i++)
            locs[i] = ResourceLocation.Parse(br.ReadString());
        // Заполняем чанк
        int count = chunk.Blocks.Length;
        for (int i = 0; i < count && br.BaseStream.Position < br.BaseStream.Length; i++)
            chunk.Blocks[i] = br.ReadUInt16();
        
        return true;
    }

    public static void SaveAll(World world)
    {
        foreach (var chunk in world.Chunks.Values)
            SaveChunk(chunk);
    }
}