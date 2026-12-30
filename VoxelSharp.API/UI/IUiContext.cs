using System.Numerics;
using VoxelSharp.API.Core;

namespace VoxelSharp.API.UI;

public interface IUiContext
{
    // Экран
    int ScreenWidth { get; }
    int ScreenHeight { get; }

    // Мышь
    Vector2 MousePosition { get; }
    bool IsMouseLeftDown { get; }       // Удерживается
    bool IsMouseLeftPressed {  get; }   // Нажата в этом кадре
    bool IsMouseRightPressed { get; }
    
    // Screen
    bool IsScreenOpen { get; }
    
    // Примитивы
    void DrawRect(Rect rect, Color color);
    void DrawRectOutline(Rect rect, Color color, float thickness = 1f);
    void DrawText(string text, Vector2 position, int fontSize, Color color);
    void DrawTexture(Identifier textureId, Rect dest, Color? tint = null);
    void DrawTextureRect(Identifier textureId, Rect source, Vector2 position, Color? tint = null);
    
    /// <summary>Close current screen.</summary>
    void Close();
}