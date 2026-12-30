using System.Numerics;

namespace VoxelSharp.API.Player;

public interface IPlayer
{
    Vector3 Position { get; }
    Vector3 Velocity { get; }
    bool IsGrounded { get; }
    
    
    public void Teleport(Vector3 position);
}