using VoxelSharp.API.Blocks;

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