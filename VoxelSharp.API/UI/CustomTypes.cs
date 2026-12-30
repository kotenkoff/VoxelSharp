using System.Numerics;

namespace VoxelSharp.API.UI;

public readonly record struct Color(byte R, byte G, byte B, byte A = 255)
{
    public static Color White => new(255, 255, 255);
    public static Color Black => new(0, 0, 0);
    public static Color Transparent => new(0, 0, 0, 0);
}

public readonly record struct Rect(float X, float Y, float Width, float Height)
{
    public bool Contains(Vector2 point) => point.X >= X && point.X < X + Width && point.Y >= Y && point.Y < Y + Height;
}