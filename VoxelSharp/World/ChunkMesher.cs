using System.Numerics;
using System.Runtime.InteropServices;
using Raylib_cs;
using VoxelSharp.API;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.Graphics;
using Color = VoxelSharp.API.UI.Color;

namespace VoxelSharp.World;

internal static class ChunkMesher
{
    private static readonly float[] AoFactors = [0.35f, 0.58f, 0.78f, 1.0f];
    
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

        // Проверка, отбрасывает ли блок тень AO (если появятся прозрачные блоки, можно проверять def.IsOpaque)
        bool IsOccluding(int wx, int wy, int wz) => GetBlockCached(wx, wy, wz) != 0;
        
        int baseX = pos.X * Chunk.SIZE_X;
        int baseZ = pos.Z * Chunk.SIZE_Z;

        List<Vertex> verts = new(4096);
        List<ushort> idxs = new(4096);
        
        for (int y = 0; y < Chunk.SIZE_Y; y++)
        for (int z = 0; z < Chunk.SIZE_Z; z++)
        for (int x = 0; x < Chunk.SIZE_X; x++)
        {
            int wx = baseX + x;
            int wz = baseZ + z;
            
            ushort block = GetBlockCached(baseX + x, y, baseZ + z);
            if (block == 0) continue;
            
            var def = BlockRegistry.GetDefinition(block);
            
            // +Z (передняя грань) -> плоскость перед гранью: wz + 1
            if (!IsOccluding(wx, y, wz + 1))
            {
                int fz = wz + 1;
                bool l  = IsOccluding(wx - 1, y,     fz), r  = IsOccluding(wx + 1, y,     fz);
                bool d  = IsOccluding(wx,     y - 1, fz), u  = IsOccluding(wx,     y + 1, fz);
                bool dl = IsOccluding(wx - 1, y - 1, fz), dr = IsOccluding(wx + 1, y - 1, fz);
                bool ur = IsOccluding(wx + 1, y + 1, fz), ul = IsOccluding(wx - 1, y + 1, fz);

                AddFace(def.TexturesIds.Side, verts, idxs,
                    new Vector3(wx,     y,     fz), new Vector3(wx + 1, y,     fz),
                    new Vector3(wx + 1, y + 1, fz), new Vector3(wx,     y + 1, fz),
                    new Vector3(0, 0, 1),
                    CalcAo(d, l, dl), CalcAo(d, r, dr), CalcAo(u, r, ur), CalcAo(u, l, ul));
            }

            // -Z (задняя) -> плоскость перед гранью: wz - 1
            if (!IsOccluding(wx, y, wz - 1))
            {
                int fz = wz - 1;
                bool l  = IsOccluding(wx - 1, y,     fz), r  = IsOccluding(wx + 1, y,     fz);
                bool d  = IsOccluding(wx,     y - 1, fz), u  = IsOccluding(wx,     y + 1, fz);
                bool dr = IsOccluding(wx + 1, y - 1, fz), dl = IsOccluding(wx - 1, y - 1, fz);
                bool ul = IsOccluding(wx - 1, y + 1, fz), ur = IsOccluding(wx + 1, y + 1, fz);

                AddFace(def.TexturesIds.Side, verts, idxs,
                    new Vector3(wx + 1, y,     wz), new Vector3(wx,     y,     wz),
                    new Vector3(wx,     y + 1, wz), new Vector3(wx + 1, y + 1, wz),
                    new Vector3(0, 0, -1),
                    CalcAo(d, r, dr), CalcAo(d, l, dl), CalcAo(u, l, ul), CalcAo(u, r, ur));
            }

            // +X (правая) -> плоскость перед гранью: wx + 1
            if (!IsOccluding(wx + 1, y, wz))
            {
                int fx = wx + 1;
                bool s  = IsOccluding(fx, y,     wz + 1), n  = IsOccluding(fx, y,     wz - 1);
                bool d  = IsOccluding(fx, y - 1, wz),     u  = IsOccluding(fx, y + 1, wz);
                bool ds = IsOccluding(fx, y - 1, wz + 1), dn = IsOccluding(fx, y - 1, wz - 1);
                bool un = IsOccluding(fx, y + 1, wz - 1), us = IsOccluding(fx, y + 1, wz + 1);

                AddFace(def.TexturesIds.Side, verts, idxs,
                    new Vector3(fx, y,     wz + 1), new Vector3(fx, y,     wz),
                    new Vector3(fx, y + 1, wz),     new Vector3(fx, y + 1, wz + 1),
                    new Vector3(1, 0, 0),
                    CalcAo(d, s, ds), CalcAo(d, n, dn), CalcAo(u, n, un), CalcAo(u, s, us));
            }

            // -X (левая) -> плоскость перед гранью: wx - 1
            if (!IsOccluding(wx - 1, y, wz))
            {
                int fx = wx - 1;
                bool s  = IsOccluding(fx, y,     wz + 1), n  = IsOccluding(fx, y,     wz - 1);
                bool d  = IsOccluding(fx, y - 1, wz),     u  = IsOccluding(fx, y + 1, wz);
                bool dn = IsOccluding(fx, y - 1, wz - 1), ds = IsOccluding(fx, y - 1, wz + 1);
                bool us = IsOccluding(fx, y + 1, wz + 1), un = IsOccluding(fx, y + 1, wz - 1);

                AddFace(def.TexturesIds.Side, verts, idxs,
                    new Vector3(wx, y,     wz),     new Vector3(wx, y,     wz + 1),
                    new Vector3(wx, y + 1, wz + 1), new Vector3(wx, y + 1, wz),
                    new Vector3(-1, 0, 0),
                    CalcAo(d, n, dn), CalcAo(d, s, ds), CalcAo(u, s, us), CalcAo(u, n, un));
            }

            // +Y (верх) -> плоскость перед гранью: y + 1
            if (!IsOccluding(wx, y + 1, wz))
            {
                int fy = y + 1;
                bool s  = IsOccluding(wx,     fy, wz + 1), n  = IsOccluding(wx,     fy, wz - 1);
                bool w  = IsOccluding(wx - 1, fy, wz),     e  = IsOccluding(wx + 1, fy, wz);
                bool sw = IsOccluding(wx - 1, fy, wz + 1), se = IsOccluding(wx + 1, fy, wz + 1);
                bool ne = IsOccluding(wx + 1, fy, wz - 1), nw = IsOccluding(wx - 1, fy, wz - 1);

                AddFace(def.TexturesIds.Top, verts, idxs,
                    new Vector3(wx,     fy, wz + 1), new Vector3(wx + 1, fy, wz + 1),
                    new Vector3(wx + 1, fy, wz),     new Vector3(wx,     fy, wz),
                    new Vector3(0, 1, 0),
                    CalcAo(s, w, sw), CalcAo(s, e, se), CalcAo(n, e, ne), CalcAo(n, w, nw));
            }

            // -Y (низ) -> плоскость перед гранью: y - 1
            if (!IsOccluding(wx, y - 1, wz))
            {
                int fy = y - 1;
                bool s  = IsOccluding(wx,     fy, wz + 1), n  = IsOccluding(wx,     fy, wz - 1);
                bool w  = IsOccluding(wx - 1, fy, wz),     e  = IsOccluding(wx + 1, fy, wz);
                bool nw = IsOccluding(wx - 1, fy, wz - 1), ne = IsOccluding(wx + 1, fy, wz - 1);
                bool se = IsOccluding(wx + 1, fy, wz + 1), sw = IsOccluding(wx - 1, fy, wz + 1);

                AddFace(def.TexturesIds.Bottom, verts, idxs,
                    new Vector3(wx,     y, wz),     new Vector3(wx + 1, y, wz),
                    new Vector3(wx + 1, y, wz + 1), new Vector3(wx,     y, wz + 1),
                    new Vector3(0, -1, 0),
                    CalcAo(n, w, nw), CalcAo(n, e, ne), CalcAo(s, e, se), CalcAo(s, w, sw));
            }
        }
    
        return (verts, idxs);
    }

    private static int CalcAo(bool side1, bool side2, bool corner)
    {
        if (side1 && side2) return 0;
        return 3 - ((side1 ? 1 : 0) + (side2 ? 1 : 0) + (corner ? 1 : 0));
    }
    
    private static Color ApplyAo(Color baseColor, int aoLevel)
    {
        float f = AoFactors[aoLevel];
        return new Color(
            (byte)(baseColor.R * f),
            (byte)(baseColor.G * f),
            (byte)(baseColor.B * f),
            baseColor.A
        );
    }
    
    private static void AddFace(Identifier textureId, List<Vertex> verts, List<ushort> idxs,
        Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal,
        int aoA, int aoB, int aoC, int aoD)
    {
        var baseColor = normal.Y > 0.5f ? new Color(180, 200, 180)
            : normal.Y < -0.5f ? new Color(80, 80, 80)
            : new Color(150, 140, 140);

        ushort start = (ushort)verts.Count;
        var uv = TextureAtlas.GetUv(textureId);

        verts.Add(new Vertex { Position = a, TexCoord = new Vector2(uv.U0, uv.V1), Normal = normal, Color = ApplyAo(baseColor, aoA) });
        verts.Add(new Vertex { Position = b, TexCoord = new Vector2(uv.U1, uv.V1), Normal = normal, Color = ApplyAo(baseColor, aoB) });
        verts.Add(new Vertex { Position = c, TexCoord = new Vector2(uv.U1, uv.V0), Normal = normal, Color = ApplyAo(baseColor, aoC) });
        verts.Add(new Vertex { Position = d, TexCoord = new Vector2(uv.U0, uv.V0), Normal = normal, Color = ApplyAo(baseColor, aoD) });

        // AO Flip: проводим диагональ между более светлыми вершинами, чтобы избежать полос в углах
        if (aoA + aoC > aoB + aoD)
        {
            idxs.Add(start);     idxs.Add((ushort)(start + 1)); idxs.Add((ushort)(start + 2));
            idxs.Add(start);     idxs.Add((ushort)(start + 2)); idxs.Add((ushort)(start + 3));
        }
        else
        {
            idxs.Add((ushort)(start + 1)); idxs.Add((ushort)(start + 2)); idxs.Add((ushort)(start + 3));
            idxs.Add((ushort)(start + 1)); idxs.Add((ushort)(start + 3)); idxs.Add(start);
        }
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