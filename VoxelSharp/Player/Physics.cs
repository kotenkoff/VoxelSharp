namespace VoxelSharp.Player;

internal static class Physics
{
    public const float GRAVITY = 9.81f;
    
    public static bool IsCollidesWithWorld(World.World world, Aabb box)
    {
        int minX = (int)MathF.Floor(box.Min.X);
        int minY = (int)MathF.Floor(box.Min.Y);
        int minZ = (int)MathF.Floor(box.Min.Z);
        int maxX = (int)MathF.Floor(box.Max.X - 0.0001f); // -epsilon, чтобы не захватить соседний блок при точном касании
        int maxY = (int)MathF.Floor(box.Max.Y - 0.0001f);
        int maxZ = (int)MathF.Floor(box.Max.Z - 0.0001f);

        for (int y = minY; y <= maxY; y++)
        for (int z = minZ; z <= maxZ; z++)
        for (int x = minX; x <= maxX; x++)
        {
            if (world.GetBlock(x, y, z) != 0) // 0 = воздух
                return true;
        }
        return false;
    }
}