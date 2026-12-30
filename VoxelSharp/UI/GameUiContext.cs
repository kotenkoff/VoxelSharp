using System.Numerics;
using Raylib_cs;
using VoxelSharp.API.Core;
using VoxelSharp.API.UI;
using VoxelSharp.Core;
using VoxelSharp.Graphics;
using Color = VoxelSharp.API.UI.Color;

namespace VoxelSharp.UI;

public class GameUiContext : IUiContext
{
    public int ScreenWidth { get; private set; }
    public int ScreenHeight { get; private set; }
    
    public Vector2 MousePosition { get; private set; }
    public bool IsMouseLeftDown { get; private set; }
    public bool IsMouseLeftPressed { get; private set; }
    public bool IsMouseRightPressed { get; private set; }

    public bool IsScreenOpen { get; internal set; } = false;

    public bool CloseRequested { get; private set; }
    public void ResetCloseFlag() => CloseRequested = false;
    
    public void Close() => CloseRequested = true;


    public void Update(FrameInput input, int screenWidth, int screenHeight)
    {
        ScreenWidth = screenWidth;
        ScreenHeight = screenHeight;
        
        MousePosition = input.MousePosition;
        IsMouseLeftDown = input.LeftClickHeld;
        IsMouseLeftPressed = input.LeftClick;
        IsMouseRightPressed = input.RightClick;
    }
    
    public void DrawRect(Rect rect, Color color)
    {
        Raylib.DrawRectangleRec(new Rectangle(rect.X, rect.Y, rect.Width, rect.Height), color.ToRaylibColor());
    }

    public void DrawRectOutline(Rect rect, Color color, float thickness = 1)
    {
        Raylib.DrawRectangleLinesEx(new Rectangle(rect.X, rect.Y, rect.Width, rect.Height), thickness,
            color.ToRaylibColor());
    }

    public void DrawText(string text, Vector2 position, int fontSize, Color color)
    {
        Raylib.DrawText(text, (int)position.X, (int)position.Y, fontSize, color.ToRaylibColor());
    }

    public void DrawTexture(Identifier textureId, Rect dest, Color? tint = null)
    {
        var srcRect = TextureAtlas.GetPixelRectangle(textureId);
        Raylib.DrawTexturePro(TextureAtlas.Texture, srcRect, dest.ToRaylibRect(), Vector2.Zero, 0, tint?.ToRaylibColor() ?? Raylib_cs.Color.White);
    }

    public void DrawTextureRect(Identifier textureId, Rect source, Vector2 position, Color? tint = null)
    {
        Raylib.DrawTextureRec(TextureAtlas.Texture, source.ToRaylibRect(), position,  tint?.ToRaylibColor() ?? Raylib_cs.Color.White);
    }
}