using System.Numerics;

namespace VoxelSharp.Player;

internal record struct Aabb(Vector3 Min, Vector3 Max)
{
    public static bool Intersects(Aabb a, Aabb b)
    {
        return a.Min.X < b.Max.X && a.Max.X > b.Min.X &&
               a.Min.Y < b.Max.Y && a.Max.Y > b.Min.Y &&
               a.Min.Z < b.Max.Z && a.Max.Z > b.Min.Z;
    }

    public static Aabb GetBlockAabb(int wx, int wy, int wz) => new(
        new Vector3(wx, wy, wz), new Vector3(wx + 1, wy + 1, wz + 1));
}