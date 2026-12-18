using System.Numerics;
using Raylib_cs;

namespace VoxelSharp.Core;

internal readonly struct FrameInput
{
    // Held (зажато)
    public bool W { get; private init; }
    public bool A { get; private init; }
    public bool S { get; private init; }
    public bool D { get; private init; }
    public bool Space { get; private init; }
    public bool LeftShift { get; private init; }
    // Pressed (нажато в этом кадре)
    public bool SpacePressed { get; init; }
    public bool MenuPressed { get; init; }
    public bool CursorTogglePressed { get; init; }
    // Mouse
    public bool LeftClick { get; private init; }
    public bool RightClick { get; private init; }
    public float MouseWheel { get; init; }
    public Vector2 MousePos { get; init; }
    // Look delta (мышь)
    public Vector2 MouseDelta { get; init; }
    // [1..9]
    public bool One { get; private init; }
    public bool Two { get; private init; }
    public bool Three { get; private init; }
    public bool Four { get; private init; }
    public bool Five { get; private init; }
    public bool Six { get; private init; }
    public bool Seven { get; private init; }
    public bool Eight { get; private init; }
    public bool Nine { get; private init; }
    // Клавиши
    public bool Esc { get; private init; }

    public static FrameInput Capture()
    {
        return new FrameInput()
        {
            W = Raylib.IsKeyDown(KeyboardKey.W),
            A = Raylib.IsKeyDown(KeyboardKey.A),
            S = Raylib.IsKeyDown(KeyboardKey.S),
            D = Raylib.IsKeyDown(KeyboardKey.D),
            Space = Raylib.IsKeyDown(KeyboardKey.Space),
            LeftShift = Raylib.IsKeyDown(KeyboardKey.LeftShift),
            SpacePressed = Raylib.IsKeyPressed(KeyboardKey.Space),
            MenuPressed = Raylib.IsKeyPressed(KeyboardKey.E),
            CursorTogglePressed = Raylib.IsKeyPressed(KeyboardKey.Tab),
            LeftClick = Raylib.IsMouseButtonPressed(MouseButton.Left),
            RightClick = Raylib.IsMouseButtonPressed(MouseButton.Right),
            MouseWheel = Raylib.GetMouseWheelMove(),
            MousePos = Raylib.GetMousePosition(),
            MouseDelta = Raylib.GetMouseDelta(),
            One = Raylib.IsKeyPressed(KeyboardKey.One),
            Two = Raylib.IsKeyPressed(KeyboardKey.Two),
            Three = Raylib.IsKeyPressed(KeyboardKey.Three),
            Four = Raylib.IsKeyPressed(KeyboardKey.Four),
            Five = Raylib.IsKeyPressed(KeyboardKey.Five),
            Six = Raylib.IsKeyPressed(KeyboardKey.Six),
            Seven = Raylib.IsKeyPressed(KeyboardKey.Seven),
            Eight = Raylib.IsKeyPressed(KeyboardKey.Eight),
            Nine = Raylib.IsKeyPressed(KeyboardKey.Nine),
            Esc =  Raylib.IsKeyPressed(KeyboardKey.Escape),
        };
    }
}