using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Player;
using VoxelSharp.API.UI;

namespace VoxelSharp.API.World;

public interface IWorldAccess
{
    // Core
    public Identifier GetBlock(BlockPos pos);
    public BlockDefinition? GetBlockDefinition(BlockPos pos);
    public void SetBlock(BlockPos pos, Identifier block);

    // Block data
    public bool TryGetBlockData<T>(BlockPos pos, out T data) where T : class, IBlockData;
    public void SetBlockData(BlockPos pos, IBlockData data);
    public void RemoveBlockData(BlockPos pos);
    
    // Tickable blocks
    public void ActivateBlock(BlockPos pos);
    public void DeactivateBlock(BlockPos pos);
    
    // Player
    public IPlayer GetPlayer();
    
    // UI
    public void OpenScreen(IUiScreen screen);
}