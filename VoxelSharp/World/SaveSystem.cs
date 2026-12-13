using Serilog;
using VoxelSharp.API;
using VoxelSharp.API.Blocks;

namespace VoxelSharp.World;

internal static class SaveSystem
{
    private const string SaveDir = "saves/world1";

    public static void SaveChunk(Chunk chunk)
    {
        if (!chunk.IsDirty) return;
        
        Directory.CreateDirectory(SaveDir);
        string path = Path.Combine(SaveDir, $"chunk_{chunk.Pos.X}_{chunk.Pos.Z}.bin");

        HashSet<ushort> uniqueIds = [.. chunk.Blocks];
        uniqueIds.Remove(0);
        
        var palette = new List<ResourceLocation>();
        var idToIndex = new Dictionary<ushort, ushort>();
        foreach (var id in uniqueIds)
        {
            idToIndex[id] = (ushort)(palette.Count + 1);
            palette.Add(BlockRegistry.GetDefinition(id).Name);
        }

        using var fs = File.Create(path);
        using var bw = new BinaryWriter(fs);
        
        bw.Write((ushort)palette.Count);
        foreach (var rl in palette)
            bw.Write(rl.ToString());

        foreach (var blockId in chunk.Blocks)
            bw.Write(blockId == 0 ? (ushort)0 : idToIndex[blockId]);
    }

    public static bool TryLoadChunk(Chunk chunk)
    {
        string path = Path.Combine(SaveDir, $"chunk_{chunk.Pos.X}_{chunk.Pos.Z}.bin");
        if (!File.Exists(path)) return false;
        
        using var fs = File.OpenRead(path);
        using var br = new BinaryReader(fs);
        
        ushort paletteCount = br.ReadUInt16();
        var paletteIds = new ushort[paletteCount];
        for (int i = 0; i < paletteCount; i++)
        {
            var rl = ResourceLocation.Parse(br.ReadString());
            if (BlockRegistry.TryGetId(rl, out var id))
                paletteIds[i] = id;
            else
            {
                Log.Warning("Неизвестный блок '{Block}' в сохранении, использование воздуха", rl.ToString());
                paletteIds[i] = 0;
            }
        }

        for (int i = 0; i < chunk.Blocks.Length; i++)
        {
            ushort idx = br.ReadUInt16();
            chunk.Blocks[i] = idx == 0 ? (ushort)0 : paletteIds[idx - 1];
        }

        chunk.IsDirty = true;
        
        return true;
    }

    public static void SaveAll(World world)
    {
        foreach (var chunk in world.Chunks.Values)
            SaveChunk(chunk);
    }
}