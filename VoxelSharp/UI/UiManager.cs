using Raylib_cs;
using VoxelSharp.API.UI;

namespace VoxelSharp.UI;

internal class UiManager
{
    private IUiScreen? _activeScreen;
    private readonly GameUiContext _context = new();
    
    public bool HasActiveScreen => _activeScreen is not null;
    
    
    #region Screen

    public void Open(IUiScreen screen)
    {
        _activeScreen = screen;
        _context.ResetCloseFlag();
        _context.IsScreenOpen = true;
        Raylib.EnableCursor();
    }

    public void Close()
    {
        _activeScreen = null;
        _context.ResetCloseFlag();
        _context.IsScreenOpen = false;
        Raylib.DisableCursor();
    }

    public void Update(float dt)
    {
        if (_activeScreen is null) return;

        _activeScreen.Update(_context, dt);

        if (_context.CloseRequested)
            Close();
    }

    public void Draw()
    {
        _activeScreen?.Draw(_context);
    }

    #endregion

    #region Hud

    public void DrawHuds()
    {
        foreach (var hud in HudRegistry.GetAll())
            hud.Draw(_context);
    }

    #endregion
}