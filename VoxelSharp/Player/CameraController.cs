using System.Numerics;
using Raylib_cs;
using VoxelSharp.Core;

namespace VoxelSharp.Player;

internal static class CameraController
{
    private static float _yaw = 0f;
    private static float _pitch = 0f;
    
    public static void UpdateCamera(ref Camera3D cam, float deltaTime, ref FrameInput input, bool mouseLook)
    {
        if (mouseLook)
        {
            Vector2 md = input.MouseDelta;
            const float sensitivity = 0.12f;
            _yaw -= md.X * sensitivity;
            _pitch -= md.Y * sensitivity;
            _pitch = Math.Clamp(_pitch, -89f, 89f);
        }
        
        // Направление взгляда из углов
        float yaw = _yaw * MathF.PI / 180f;
        float pitch = _pitch * MathF.PI / 180f;

        Vector3 forward = new(
            MathF.Cos(pitch) * MathF.Sin(yaw),
            MathF.Sin(pitch),
            MathF.Cos(pitch) * MathF.Cos(yaw)
        );
        
        cam.Target = cam.Position + forward;
    }
    
    public static Vector3 GetDirection(ref Camera3D cam) => cam.Target - cam.Position;
}