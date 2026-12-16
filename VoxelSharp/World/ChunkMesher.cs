using System.Numerics;
using System.Runtime.InteropServices;
using Raylib_cs;
using VoxelSharp.API;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.Graphics;

namespace VoxelSharp.World;

internal static class ChunkMesher
{
    public static (List<Vertex>, List<ushort>) BuildMesh(World world, ChunkPos pos)
    {
        // Кеш 3x3 соседей
        Chunk?[] nb = new Chunk?[9];
        for (int dz = -1; dz <= 1; dz++)
        for (int dx = -1; dx <= 1; dx++)
            world.Chunks.TryGetValue(new ChunkPos(pos.X + dx, pos.Z + dz),
                out nb[(dz + 1) * 3 + (dx + 1)]);

        if (nb[4] == null)
            return ([], []);
        var self = nb[4];
        
        // Локальный GetBlock через кеш
        ushort GetBlockCached(int wx, int wy, int wz)
        {
            if (wy < 0 || wy >= Chunk.SIZE_Y) return 0;
            int cdx = Utils.FloorDiv(wx, Chunk.SIZE_X) - pos.X;
            int cdz = Utils.FloorDiv(wz, Chunk.SIZE_Z) - pos.Z;
            if (cdx < -1 || cdx > 1 || cdz < -1 || cdz > 1) return 0;
            var chunk = nb[(cdz + 1) * 3 + cdx + 1];
            if (chunk == null) return 0;
            return chunk.Get(wx - (pos.X + cdx) * Chunk.SIZE_X, wy, wz - (pos.Z + cdz) * Chunk.SIZE_Z);
        }
        
        int baseX = pos.X * Chunk.SIZE_X;
        int baseZ = pos.Z * Chunk.SIZE_Z;

        List<Vertex> verts = new(4096);
        List<ushort> idxs = new(4096);
        
        for (int y = 0; y < Chunk.SIZE_Y; y++)
        for (int z = 0; z < Chunk.SIZE_Z; z++)
        for (int x = 0; x < Chunk.SIZE_X; x++)
        {
            ushort block = GetBlockCached(baseX + x, y, baseZ + z);
            if (block == 0) continue;
            
            var def = BlockRegistry.GetDefinition(block);
            
            // +Z (передняя грань)
            if (GetBlockCached(baseX + x, y, baseZ + z + 1) == 0)
                AddFace(def.TexturesIds.Side, verts, idxs,
                    new Vector3(baseX + x,   y,   baseZ + z+1), new Vector3(baseX + x+1, y,   baseZ + z+1),
                    new Vector3(baseX + x+1, y+1, baseZ + z+1), new Vector3(baseX + x,   y+1, baseZ + z+1),
                    new Vector3(0, 0, 1));
    
            // -Z (задняя)
            if (GetBlockCached(baseX + x, y, baseZ + z - 1) == 0)
                AddFace(def.TexturesIds.Side, verts, idxs,
                    new Vector3(baseX + x+1, y,   baseZ + z), new Vector3(baseX + x,   y,   baseZ + z),
                    new Vector3(baseX + x,   y+1, baseZ + z), new Vector3(baseX + x+1, y+1, baseZ + z),
                    new Vector3(0, 0, -1));
    
            // +X (правая)
            if (GetBlockCached(baseX + x + 1, y, baseZ + z) == 0)
                AddFace(def.TexturesIds.Side, verts, idxs,
                    new Vector3(baseX + x+1, y,   baseZ + z+1), new Vector3(baseX + x+1, y,   baseZ + z),
                    new Vector3(baseX + x+1, y+1, baseZ + z),   new Vector3(baseX + x+1, y+1, baseZ + z+1),
                    new Vector3(1, 0, 0));
    
            // -X (левая)
            if (GetBlockCached(baseX + x - 1, y, baseZ + z) == 0)
                AddFace(def.TexturesIds.Side, verts, idxs,
                    new Vector3(baseX + x, y,   baseZ + z),   new Vector3(baseX + x, y,   baseZ + z+1),
                    new Vector3(baseX + x, y+1, baseZ + z+1), new Vector3(baseX + x, y+1, baseZ + z),
                    new Vector3(-1, 0, 0));
    
            // +Y (верх)
            if (GetBlockCached(baseX + x, y + 1, baseZ + z) == 0)
                AddFace(def.TexturesIds.Top, verts, idxs,
                    new Vector3(baseX + x,   y+1, baseZ + z+1), new Vector3(baseX + x+1, y+1, baseZ + z+1),
                    new Vector3(baseX + x+1, y+1, baseZ + z),   new Vector3(baseX + x,   y+1, baseZ + z),
                    new Vector3(0, 1, 0));
    
            // -Y (низ)
            if (GetBlockCached(baseX + x, y - 1, baseZ + z) == 0)
                AddFace(def.TexturesIds.Bottom,  verts, idxs,
                    new Vector3(baseX + x,   y, baseZ + z),   new Vector3(baseX + x+1, y, baseZ + z),
                    new Vector3(baseX + x+1, y, baseZ + z+1), new Vector3(baseX + x,   y, baseZ + z+1),
                    new Vector3(0, -1, 0));
        }
    
        return (verts, idxs);
    }
    
    private static void AddFace(ResourceLocation textureId, List<Vertex> verts, List<ushort> idxs,
        Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
    {
        var color = normal.Y > 0.5f ? new Color(180, 200, 180)
            : normal.Y < -0.5f ? new Color(80, 80, 80)
            : new Color(150, 140, 140);
    
        ushort start = (ushort)verts.Count;
        var uv = TextureAtlas.GetUv(textureId);
    
        // Текстурные координаты по умолчанию (0,0), (1,0), (1,1), (0,1)
        verts.Add(new Vertex { Position = a, TexCoord = new Vector2(uv.U0, uv.V1), Normal = normal, Color = color});
        verts.Add(new Vertex { Position = b, TexCoord = new Vector2(uv.U1, uv.V1), Normal = normal, Color = color});
        verts.Add(new Vertex { Position = c, TexCoord = new Vector2(uv.U1, uv.V0), Normal = normal, Color = color});
        verts.Add(new Vertex { Position = d, TexCoord = new Vector2(uv.U0, uv.V0), Normal = normal, Color = color});

        // Два треугольника: (0,1,2) и (0,2,3)
        idxs.Add(start);     idxs.Add((ushort)(start + 1)); idxs.Add((ushort)(start + 2));
        idxs.Add(start);     idxs.Add((ushort)(start + 2)); idxs.Add((ushort)(start + 3));
    }
}


[StructLayout(LayoutKind.Sequential)]
internal struct Vertex
{
    public Vector3 Position;
    public Vector2 TexCoord;
    public Vector3 Normal;
    public Color Color;
}