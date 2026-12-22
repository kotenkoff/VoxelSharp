using Serilog;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;

namespace VoxelSharp.World;

internal static class SaveSystem
{
    private const string SaveDir = "saves/world1";

    public static void SaveChunk(Chunk chunk, IEnumerable<((int lx, int ly, int lz), IBlockData)> blocksData)
    {
        Directory.CreateDirectory(SaveDir);
        string path = Path.Combine(SaveDir, $"chunk_{chunk.Pos.X}_{chunk.Pos.Z}.bin");

        HashSet<ushort> uniqueIds = [.. chunk.Blocks];
        uniqueIds.Remove(0);
        
        var palette = new List<Identifier>();
        var idToIndex = new Dictionary<ushort, ushort>();
        foreach (var id in uniqueIds)
        {
            idToIndex[id] = (ushort)(palette.Count + 1);
            palette.Add(BlockRegistry.GetDefinition(id).Name);
        }

        using var fs = File.Create(path);
        //using var gs = new GZipStream(fs, CompressionLevel.Optimal);
        using var bw = new BinaryWriter(fs);
        
        bw.Write((ushort)palette.Count);
        foreach (var rl in palette)
            bw.Write(rl.ToString());

        if (palette.Count < 256)
        {
            foreach (var blockId in chunk.Blocks)
                bw.Write(blockId == 0 ? (byte)0 : (byte)idToIndex[blockId]);
        }
        else
        {
            foreach (var blockId in chunk.Blocks)
                bw.Write(blockId == 0 ? (ushort)0 : idToIndex[blockId]);
        }

        foreach (var (pos, data) in blocksData)
        {
            bw.Write(pos.lx);
            bw.Write(pos.ly);
            bw.Write(pos.lz);
            
            var def = BlockRegistry.GetDefinition(chunk.Get(pos.lx, pos.ly, pos.lz));
            bw.Write(def.DataId.ToString() ?? throw new InvalidOperationException("DataId is null"));
            
            data.Write(bw);
        }
    }

    public static bool TryLoadChunk(Chunk chunk)
    {
        string path = Path.Combine(SaveDir, $"chunk_{chunk.Pos.X}_{chunk.Pos.Z}.bin");
        if (!File.Exists(path)) return false;
        
        using var fs = File.OpenRead(path);
        //using var gs = new GZipStream(fs, CompressionMode.Decompress);
        using var br = new BinaryReader(fs);
        
        ushort paletteCount = br.ReadUInt16();
        var paletteIds = new ushort[paletteCount];
        for (int i = 0; i < paletteCount; i++)
        {
            var rl = Identifier.Parse(br.ReadString());
            if (BlockRegistry.TryGetId(rl, out var id))
                paletteIds[i] = id;
            else
            {
                Log.Warning("[SAVE SYSTEM]: Неизвестный блок '{Block}' в сохранении, использование воздуха", rl.ToString());
                paletteIds[i] = 0;
            }
        }

        if (paletteCount < 256)
        {
            for (int i = 0; i < chunk.Blocks.Length; i++)
            {
                byte idx = br.ReadByte();
                chunk.Blocks[i] = idx == 0 ? (ushort)0 : paletteIds[idx - 1];
            }
        }
        else
        {
            for (int i = 0; i < chunk.Blocks.Length; i++)
            {
                ushort idx = br.ReadUInt16();
                chunk.Blocks[i] = idx == 0 ? (ushort)0 : paletteIds[idx - 1];
            }
        }
        
        return true;
    }

    public static void SaveAll(World world)
    {
        foreach (var (cpos, chunk) in world.Chunks)
            SaveChunk(chunk, world.GetBlockDataInChunk(cpos));
    }
}