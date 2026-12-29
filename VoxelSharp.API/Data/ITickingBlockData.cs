using VoxelSharp.API.Core;
using VoxelSharp.API.World;

namespace VoxelSharp.API.Blocks;

public interface ITickingBlockData : IBlockData
{
    /// <summary>Block tick. If active, it is called every world tick.</summary>
    /// <param name="world">The world in which the block is located.</param>
    /// <param name="pos">Block position.</param>
    /// <param name="dt">Delta Time</param>
    /// <returns><c>true</c> - keep ticking, <c>false</c> - stop ticking.</returns>
    bool OnTick(IWorldAccess world, BlockPos pos, float dt);
}