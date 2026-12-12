using System.Numerics;
using Raylib_cs;

namespace VoxelSharp.Player;

public static class FreeCamera
{
    public static void Update(ref Camera3D cam, float deltaTime, bool mouseLook)
    {
        throw  new NotImplementedException();
    }
    
    public static Vector3 GetDirection(ref Camera3D cam) => cam.Target - cam.Position;
}