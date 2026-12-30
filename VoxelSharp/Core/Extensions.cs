using System.Numerics;
using VoxelSharp.API.Core;
using VoxelSharp.Player;
using ApiColor = VoxelSharp.API.UI.Color;
using RaylibColor = Raylib_cs.Color;
using ApiRect = VoxelSharp.API.UI.Rect;
using RaylibRect = Raylib_cs.Rectangle;

namespace VoxelSharp.Core;

internal static class Extensions
{
    extension(RaycastResult hit)
    {
        public BlockPos ToBlockPos() => new BlockPos(hit.X, hit.Y, hit.Z);
        public Vector3 NormalToVec3() => new Vector3(hit.NormalX, hit.NormalY, hit.NormalZ);
    }

    extension(ApiColor color)
    {
        public RaylibColor ToRaylibColor() => new RaylibColor(color.R, color.G, color.B, color.A);
    }

    extension(ApiRect rect)
    {
        public RaylibRect ToRaylibRect() => new RaylibRect(rect.X, rect.Y, rect.Width, rect.Height);
    }
}