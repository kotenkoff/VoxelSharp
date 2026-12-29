using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;

namespace VoxelSharp.API.World;

public interface IWorldAccess
{
    public Identifier GetBlock(BlockPos pos);
    public BlockDefinition? GetBlockDefinition(BlockPos pos);
    public void SetBlock(BlockPos pos, Identifier block);

    public bool TryGetBlockData<T>(BlockPos pos, out T data) where T : class, IBlockData;
    public void SetBlockData(BlockPos pos, IBlockData data);
    public void RemoveBlockData(BlockPos pos);
    
    public void ActivateBlock(BlockPos pos);
    public void DeactivateBlock(BlockPos pos);
}