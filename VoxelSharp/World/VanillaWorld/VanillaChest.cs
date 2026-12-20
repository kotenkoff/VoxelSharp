using Serilog;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.World;

namespace VoxelSharp.World.VanillaWorld;

public class ChestData : IBlockData
{
    public void Write(BinaryWriter writer)
    {
        throw new NotImplementedException();
    }

    public void Read(BinaryReader reader)
    {
        throw new NotImplementedException();
    }
}

public class ChestDataProvider : IBlockDataProvider
{
    public IBlockData CreateNew()
    {
        return new ChestData();
    }
}

public class ChestOnInteract : IBlockOnInteract
{
    public void OnInteract(IWorldAccess world, BlockPos pos)
    {
        Log.Debug("OnInteract at {X}, {Y}, {Z}", pos.X, pos.Y, pos.Z);
    }
}