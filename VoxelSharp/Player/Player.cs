using System.Numerics;
using Raylib_cs;

namespace VoxelSharp.Player;

internal class Player
{
    public Vector3 Position;
    public Vector3 Velocity;

    public const float Width = 0.6f;
    public const float Height = 1.8f;

    public bool IsGrounded;


    private float _lastGroundedTime = -999f;
    private float _lastJumpPressTime = -999f;
    private float _elapsed = 0.0f;


    public void Update(World.World world, float dt, ref Camera3D cam, bool canLook)
    {
        IsGrounded = false;

        Vector3 forward = CameraController.GetDirection(ref cam);
        forward.Y = 0;
        forward = Vector3.Normalize(forward);
        Vector3 right = Vector3.Cross(Vector3.UnitY, forward);

        float speed = 5f;

        Vector3 wishDir = Vector3.Zero;
        
        if (Raylib.IsKeyDown(KeyboardKey.W)) wishDir.Z += 1f;
        if (Raylib.IsKeyDown(KeyboardKey.S)) wishDir.Z -= 1f;
        if (Raylib.IsKeyDown(KeyboardKey.D)) wishDir.X += 1f;
        if (Raylib.IsKeyDown(KeyboardKey.A)) wishDir.X -= 1f;
        if (Raylib.IsKeyDown(KeyboardKey.LeftShift)) speed *= 1.5f;
        
        wishDir = (forward * wishDir.Z) + (right * wishDir.X);
        if (wishDir != Vector3.Zero) wishDir = Vector3.Normalize(wishDir);
        
        Velocity.X = wishDir.X * speed;
        Velocity.Z = wishDir.Z * speed;
        
        Velocity.Y -= Physics.GRAVITY * dt;

        _elapsed += dt;
        if (Raylib.IsKeyPressed(KeyboardKey.Space))
            _lastJumpPressTime = _elapsed;

        if (_elapsed - _lastJumpPressTime < .1f && _elapsed - _lastGroundedTime < .1f)
        {
            Velocity.Y = 5f;
            _lastJumpPressTime = -999f;
        }
        
        Vector3 delta = Velocity * dt;
        MoveSwept(world, delta);

        if (IsGrounded)
            _lastGroundedTime = _elapsed;
        
        cam.Position = Position + new Vector3(0, 1.62f, 0);
        CameraController.UpdateCamera(ref cam, dt, canLook);
    }
    
    
    
    public void MoveWithCollision(World.World world, Vector3 delta)
    {
        // X
        if (delta.X != 0)
        {
           Position.X += delta.X;
           if (Physics.IsCollidesWithWorld(world, GetAabb()))
           {
               Position.X -= delta.X;
               Velocity.X = 0;
           }
        }
        
        // Y (гравитация и прыжки)
        if (delta.Y != 0)
        {
            Position.Y += delta.Y;
            if (Physics.IsCollidesWithWorld(world, GetAabb()))
            {
                Position.Y -= delta.Y;
                Velocity.Y = 0;
                // Если падали вниз - значит, стоим на земле
                if (delta.Y < 0) IsGrounded = true;
            }
        }
        
        // Z
        if (delta.Z != 0)
        {
            Position.Z += delta.Z;
            if (Physics.IsCollidesWithWorld(world, GetAabb()))
            {
                Position.Z -= delta.Z;
                Velocity.Z = 0;
            }
        }
    }

    private const float MAX_STEP = 0.2f;
    public void MoveSwept(World.World world, Vector3 delta)
    {
        int steps = (int)MathF.Ceiling(MathF.Max(MathF.Abs(delta.X), Math.Max(MathF.Abs(delta.Y), MathF.Abs(delta.Z))) / MAX_STEP);
        if (steps < 1) steps = 1;
        
        Vector3 step = delta / steps;
        for (int i = 0; i < steps; i++)
            MoveWithCollision(world, step);
    }
    
    
    
    /// <summary>Возвращает <see cref="Aabb"/> коллизии игрока.</summary>
    /// <returns><see cref="Aabb"/> коллизии игрока.</returns>
    public Aabb GetAabb()
    {
        return new Aabb(
            new Vector3(Position.X - Width / 2, Position.Y, Position.Z - Width / 2),
            new Vector3(Position.X + Width / 2, Position.Y + Height, Position.Z + Width / 2)
        );
    }
}