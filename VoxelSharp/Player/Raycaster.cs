using System.Numerics;
using VoxelSharp.API.Core;

namespace VoxelSharp.Player;

internal static class Raycaster
{
    public static RaycastResult Raycast(World.World world, Vector3 origin, Vector3 direction, float maxDistance = 10f)
    {
        var result = new RaycastResult() { IsHit = false };
        
        // Нормализуем направление на всякий случай
        direction = Vector3.Normalize(direction);

        // Текущая позиция блока (целочисленная)
        int x = (int)MathF.Floor(origin.X);
        int y = (int)MathF.Floor(origin.Y);
        int z = (int)MathF.Floor(origin.Z);

        // Направление шага (1, -1 или 0, если луч идеально параллелен оси)
        int stepX = MathF.Sign(direction.X);
        int stepY = MathF.Sign(direction.Y);
        int stepZ = MathF.Sign(direction.Z);

        // Расстояние, которое нужно пройти лучу, чтобы пересечь одну границу по осям
        // Если направление 0, то расстояние бесконечно (луч никогда не пересечёт границу)
        float tDeltaX = direction.X == 0 ? float.MaxValue : MathF.Abs(1f / direction.X);
        float tDeltaY = direction.Y == 0 ? float.MaxValue : MathF.Abs(1f / direction.Y);
        float tDeltaZ = direction.Z == 0 ? float.MaxValue : MathF.Abs(1f / direction.Z);

        // Расстояние до ПЕРВОЙ границы по осям
        float tMaxX = (stepX > 0 ? (x + 1 - origin.X) : (origin.X - x)) * tDeltaX;
        float tMaxY = (stepY > 0 ? (y + 1 - origin.Y) : (origin.Y - y)) * tDeltaY;
        float tMaxZ = (stepZ > 0 ? (z + 1 - origin.Z) : (origin.Z - z)) * tDeltaZ;

        float t = 0f; // текущее пройденное расстояние

        while (t < maxDistance)
        {
            // Проверяем, есть ли блок в текущей ячейке
            if (world.GetBlock(x, y, z) != 0) // 0 - это воздух
            {
                result.IsHit = true;
                result.X = x;
                result.Y = y;
                result.Z = z;
                return result;
            }

            // Шагаем в следующий блок: выбираем ту ось, до границы которой ближе всего
            if (tMaxX < tMaxY && tMaxX < tMaxZ)
            {
                x += stepX;
                t = tMaxX;
                tMaxX += tDeltaX;
                result.NormalX = -stepX; result.NormalY = 0; result.NormalZ = 0; // Запоминаем грань
            }
            else if (tMaxY < tMaxZ)
            {
                y += stepY;
                t = tMaxY;
                tMaxY += tDeltaY;
                result.NormalX = 0; result.NormalY = -stepY; result.NormalZ = 0;
            }
            else
            {
                z += stepZ;
                t = tMaxZ;
                tMaxZ += tDeltaZ;
                result.NormalX = 0; result.NormalY = 0; result.NormalZ = -stepZ;
            }
        }

        return result; // Ничего не нашли (Hit = false)
    }
}

internal struct RaycastResult
{
    public bool IsHit;
    public int X, Y, Z;
    public int NormalX, NormalY, NormalZ;
}