namespace VoxelSharp.API.Blocks;

public interface IBlockData
{
    public void Write(BinaryWriter writer);
    public void Read(BinaryReader reader);
}