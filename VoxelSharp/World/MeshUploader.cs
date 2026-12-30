using System.Numerics;
using Raylib_cs;
using Color = VoxelSharp.API.UI.Color;

namespace VoxelSharp.World;

internal static class MeshUploader
{
    public static Mesh Upload(List<Vertex> verts, List<ushort> idxs)
    {
        Mesh mesh = new()
        {
            VertexCount = verts.Count,
            TriangleCount = idxs.Count / 3,
        };
        
        mesh.AllocVertices();
        mesh.AllocTexCoords();
        mesh.AllocNormals();
        mesh.AllocColors();
        mesh.AllocIndices();

        var positions = mesh.VerticesAs<Vector3>();
        var uvs = mesh.TexCoordsAs<Vector2>();
        var normals = mesh.NormalsAs<Vector3>();
        var colors = mesh.ColorsAs<Color>();
        var indices = mesh.IndicesAs<ushort>();
        
        for (int i = 0; i < verts.Count; i++)
        {
            positions[i] = verts[i].Position;
            uvs[i] = verts[i].TexCoord;
            normals[i] = verts[i].Normal;
            colors[i] = verts[i].Color;
        }
        for (int i = 0; i < idxs.Count; i++) indices[i] = idxs[i];
        
        Raylib.UploadMesh(ref mesh, false);
        return mesh;
    }
}