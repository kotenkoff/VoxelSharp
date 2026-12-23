using Serilog;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Data;

namespace VoxelSharp.World;

internal static class SaveSystem
{
    private const string SaveDir = "saves/world1";
    private const byte Version = 1;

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
        
        bw.Write(Version);
        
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


        var valueTuples = blocksData as ((int lx, int ly, int lz), IBlockData)[] ?? blocksData.ToArray();
        var valid = valueTuples.Where(e => chunk.Get(e.Item1.lx, e.Item1.ly, e.Item1.lz) != 0).ToArray();
        if (valueTuples.Length == 0) return;
        
        bw.Write(valueTuples.Length);
        
        foreach (var (pos, data) in valid)
        {
            var blockId = chunk.Get(pos.lx, pos.ly, pos.lz);
            if (blockId == 0) continue;
            
            var blockDef = BlockRegistry.GetDefinition(blockId);
            if (blockDef.DataId is null) continue;
            
            
            var ms = new MemoryStream();
            using (var w = new BinaryWriter(ms))
                data.Write(w);
            byte[] bytes = ms.ToArray();
            
            bw.Write(pos.lx);
            bw.Write(pos.ly);
            bw.Write(pos.lz);
            
            bw.Write(blockDef.DataId.ToString() ?? throw new InvalidOperationException());
            
            bw.Write(bytes.Length);
            bw.Write(bytes);
        }
    }

    public static bool TryLoadChunk(Chunk chunk, World world)
    {
        string path = Path.Combine(SaveDir, $"chunk_{chunk.Pos.X}_{chunk.Pos.Z}.bin");
        if (!File.Exists(path)) return false;
        
        using var fs = File.OpenRead(path);
        //using var gs = new GZipStream(fs, CompressionMode.Decompress);
        using var br = new BinaryReader(fs);
        
        byte version = br.ReadByte();
        if (version != Version)
        {
            Log.Warning("[SAVE SYSTEM]: Save version '{Version}' is not supported, regenerating chunk", version);
            return false;
        }
        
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

        if (br.BaseStream.Position != br.BaseStream.Length)
        {
            var dataCount = br.ReadInt32();
            for (int i = 0; i < dataCount; i++)
            {
                int worldX = br.ReadInt32() + chunk.Pos.X * Chunk.SIZE_X;
                int y = br.ReadInt32();
                int worldZ = br.ReadInt32() + chunk.Pos.Z * Chunk.SIZE_Z;
                
                var dataId = Identifier.Parse(br.ReadString());
                
                int size = br.ReadInt32();
                byte[] bytes = br.ReadBytes(size);
                
                if (!DataRegistry.TryCreate(dataId, out var data))
                {
                    Log.Warning("[SAVE SYSTEM]: Unknow block data '{Id}', skipping {Size} bytes", dataId, size);
                    continue;
                }
                
                using var ms = new MemoryStream(bytes);
                using var r = new BinaryReader(ms);
                data.Read(r);
                world.SetBlockData(new BlockPos(worldX, y, worldZ), data);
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