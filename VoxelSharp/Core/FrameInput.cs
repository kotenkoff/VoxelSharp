using System.Numerics;
using Raylib_cs;

namespace VoxelSharp.Core;

internal class FrameInput
{
    // Held - каждый кадр
    public bool W, A, S, D, Space, LeftShift, LeftControl, LeftClickHeld;
    public Vector2 MouseDelta, MousePosition;
    public float MouseWheel;
    
    // Pressed
    public bool SpacePressed, MenuPressed, EscPressed, CursorTogglePressed, CreativeMenuPressed;
    public bool LeftClick, RightClick;
    public bool One, Two, Three, Four, Five, Six, Seven, Eight, Nine;


    public void Update()
    {
        // Held - перезапись каждый кадр
        W = Raylib.IsKeyDown(KeyboardKey.W);
        A = Raylib.IsKeyDown(KeyboardKey.A);
        S = Raylib.IsKeyDown(KeyboardKey.S);
        D = Raylib.IsKeyDown(KeyboardKey.D);
        Space = Raylib.IsKeyDown(KeyboardKey.Space);
        LeftShift = Raylib.IsKeyDown(KeyboardKey.LeftShift);
        LeftControl = Raylib.IsKeyDown(KeyboardKey.LeftControl);
        LeftClickHeld = Raylib.IsMouseButtonDown(MouseButton.Left);
        MouseDelta = Raylib.GetMouseDelta();
        MousePosition = Raylib.GetMousePosition();
        MouseWheel = Raylib.GetMouseWheelMove();
        
        // Pressed - НЕ сбрасываем, только "накапливаем"
        if (Raylib.IsKeyPressed(KeyboardKey.Escape)) EscPressed = true;
        if (Raylib.IsKeyPressed(KeyboardKey.E)) MenuPressed = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Space)) SpacePressed = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Tab)) CursorTogglePressed = true;
        if (Raylib.IsMouseButtonPressed(MouseButton.Left)) LeftClick = true;
        if (Raylib.IsMouseButtonPressed(MouseButton.Right)) RightClick = true;
        if (Raylib.IsKeyPressed(KeyboardKey.C)) CreativeMenuPressed = true;
        
        if (Raylib.IsKeyPressed(KeyboardKey.One)) One = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Two)) Two = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Three)) Three = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Four)) Four = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Five)) Five = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Six)) Six = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Seven)) Seven = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Eight)) Eight = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Nine)) Nine = true;
    }

    public void Consume()
    {
        SpacePressed = false;
        MenuPressed = false;
        EscPressed = false;
        CursorTogglePressed = false;
        CreativeMenuPressed = false;
        
        LeftClick = false;
        RightClick = false;
        
        One = false;
        Two = false;
        Three = false;
        Four = false;
        Five = false;
        Six = false;
        Seven = false;
        Eight = false;
        Nine = false;
    }
    
    public void ConsumeMouseDelta() => MouseDelta = Vector2.Zero;
}