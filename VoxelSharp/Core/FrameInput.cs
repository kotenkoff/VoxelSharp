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
    public bool SpacePressed, MenuPressed, EscPressed, CursorTogglePressed, CreativeMenuPressed, CraftedMenuPressed;
    public bool LeftClick, RightClick;
    public bool One, Two, Three, Four, Five, Six, Seven, Eight, Nine;
    public bool F1, F2, F3, F4, F5, F6, F7, F8, F9, F10, F11, F12;      // F*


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
        if (Raylib.IsKeyPressed(KeyboardKey.V)) CraftedMenuPressed = true;
        
        if (Raylib.IsKeyPressed(KeyboardKey.One)) One = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Two)) Two = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Three)) Three = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Four)) Four = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Five)) Five = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Six)) Six = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Seven)) Seven = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Eight)) Eight = true;
        if (Raylib.IsKeyPressed(KeyboardKey.Nine)) Nine = true;
        
        if (Raylib.IsKeyPressed(KeyboardKey.F1)) F1 = true;
        if (Raylib.IsKeyPressed(KeyboardKey.F2)) F2 = true;
        if (Raylib.IsKeyPressed(KeyboardKey.F3)) F3 = true;
        if (Raylib.IsKeyPressed(KeyboardKey.F4)) F4 = true;
        if (Raylib.IsKeyPressed(KeyboardKey.F5)) F5 = true;
        if (Raylib.IsKeyPressed(KeyboardKey.F6)) F6 = true;
        if (Raylib.IsKeyPressed(KeyboardKey.F7)) F7 = true;
        if (Raylib.IsKeyPressed(KeyboardKey.F8)) F8 = true;
        if (Raylib.IsKeyPressed(KeyboardKey.F9)) F9 = true;
        if (Raylib.IsKeyPressed(KeyboardKey.F10)) F10 = true;
        if (Raylib.IsKeyPressed(KeyboardKey.F11)) F11 = true;
        if (Raylib.IsKeyPressed(KeyboardKey.F12)) F12 = true;
    }

    public void Consume()
    {
        SpacePressed = false;
        MenuPressed = false;
        EscPressed = false;
        CursorTogglePressed = false;
        CreativeMenuPressed = false;
        CraftedMenuPressed = false;
        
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
        
        F1 = false;
        F2 = false;
        F3 = false;
        F4 = false;
        F5 = false;
        F6 = false;
        F7 = false;
        F8 = false;
        F9 = false;
        F10 = false;
        F11 = false;
        F12 = false;
    }
    
    public void ConsumeMouseDelta() => MouseDelta = Vector2.Zero;
}