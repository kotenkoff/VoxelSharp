using System.Numerics;
using VoxelSharp.API.Items;
using VoxelSharp.Player;

namespace VoxelSharp.World;

internal class ItemEntity
{
    public Vector3 Position;
    public ItemStack Stack;
    //public float Age;

    public Aabb GetAabb()
    {
        return new Aabb(
            new Vector3(Position.X - 0.5f / 2f, Position.Y, Position.Z - 0.5f / 2f),
            new Vector3(Position.X + 0.5f / 2f, Position.Y + 0.5f, Position.Z + 0.5f / 2f)
        );
    }
}