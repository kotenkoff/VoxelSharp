using VoxelSharp.API.Core;
using VoxelSharp.Player;

namespace VoxelSharp.Core;

internal static class Extensions
{
    extension(RaycastResult hit)
    {
        public BlockPos ToBlockPos() => new BlockPos(hit.X, hit.Y, hit.Z);
    }
}