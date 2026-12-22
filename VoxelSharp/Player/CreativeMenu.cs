using System.Numerics;
using Raylib_cs;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Items;
using VoxelSharp.Core;
using VoxelSharp.Graphics;

namespace VoxelSharp.Player;

internal class CreativeMenu
{
    public bool IsOpen { get; private set; }

    private List<ItemDefinition> _visibleBlocks = new();   // Все, не hidden
    private int _page = 0;
    private const int COLS = 9;
    private const int ROWS = 5;
    private const int PER_PAGE = COLS * ROWS;
    
    public void Open()
    {
        IsOpen = true;
        
        if (_visibleBlocks.Count == 0)
            _visibleBlocks = ItemRegistry.GetAll().Where(i => !i.IsHidden).ToList();
        _page = 0;
        Raylib.EnableCursor();
    }

    public void Close()
    {
        IsOpen = false;
        Raylib.DisableCursor();
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    private const int slotSize = 48;
    private const int spacing = 4;
    private const int totalW = COLS * slotSize + (COLS - 1) * spacing;
    private const int totalH = ROWS * slotSize + (ROWS - 1) * spacing;

    private int startX, startY;
    
    public void Draw(int screenWidth, int screenHeight)
    {
        // Проверка, чтобы не рисовать просто так
        if (!IsOpen) return;
        if (_visibleBlocks.Count == 0) return;
        
        // Обновление данных
        startX = (screenWidth - totalW) / 2;
        startY = (screenHeight - totalH) / 2;
        
        int hovered = GetSlotUnderCursor((int)Raylib.GetMousePosition().X, (int)Raylib.GetMousePosition().Y);
        
        // "Темный" фон под меню (полупрозрачный черный)
        Raylib.DrawRectangle(0, 0, screenWidth, screenHeight, new Color(0, 0, 0, 128));
        
        // Слоты
        int startIndex = _page * PER_PAGE;
        int endIndex = Math.Min(startIndex + PER_PAGE, _visibleBlocks.Count);

        for (int i = startIndex; i < endIndex; i++)
        {
            int slot = i - startIndex;          // Номер в сетке [0..44]
            int col = slot % COLS;
            int row = slot / COLS;
            int x = startX + col * (slotSize + spacing);
            int y = startY + row * (slotSize + spacing);
            
            // Фон
            Raylib.DrawRectangle(x, y, slotSize, slotSize, new Color(40, 40, 40, 255));
            
            // Иконка
            var def = _visibleBlocks[i];
            var srcRect = TextureAtlas.GetPixelRectangle(def.Texture);
            var dstRect = new Rectangle(x + 4, y + 4, slotSize - 8, slotSize - 8);
            Raylib.DrawTexturePro(TextureAtlas.Texture, srcRect, dstRect,
                Vector2.Zero, 0f, Color.White);
            
            // Рамка (hover - ярче)
            Color border = (slot == hovered) ? Color.White : new Color(80, 80, 80, 255);
            int borderW = (slot == hovered) ? 3 : 1;
            Raylib.DrawRectangleLinesEx(new Rectangle(x, y, slotSize, slotSize), borderW, border);
        }
        
        // Номер страницы
        int totalPages = (_visibleBlocks.Count + PER_PAGE - 1) / PER_PAGE;
        string pageText = $"{_page + 1} / {totalPages}";
        int textW = Raylib.MeasureText(pageText, 20);
        Raylib.DrawText(pageText, (screenWidth - textW) / 2, startY + totalW + 10, 20, Color.White);
    }

    public void UpdateInput(int mx, int my, ref int selectedSlot, Inventory inventory)
    {
        if (!IsOpen) return;

        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            int slot = GetSlotUnderCursor(mx, my);
            if (slot == -1) return;
            
            int index = _page * PER_PAGE + slot;
            if (index >= _visibleBlocks.Count) return;
            
            var def = _visibleBlocks[index];
            inventory.SetSlot(selectedSlot, new ItemStack(def.Name, def.MaxStack));
        }
    }


    private int GetSlotUnderCursor(int mx, int my)
    {
        // Перевод координат мыши в координаты внутри сетки
        int relX = mx - startX;
        int relY = my - startY;
        if (relX < 0 || relY < 0) return -1;    // Если курсор левее/выше сетки
    
        // Определение столбца/строки
        int step = slotSize + spacing;
        int col = relX / step;
        int row = relY / step;      // Целочисленное деление позволяет это сделать
    
        if (col >= COLS || row >= ROWS) return -1;  // Если они получились больше чем у самой сетки
    
        // Проверка, что курсор не в промежутке
        int inSlotX = relX % step;
        int inSlotY = relY % step;
        if (inSlotX >= slotSize || inSlotY >= slotSize) return -1;      // В промежутке
        
        return row * COLS + col;    // Номер слота
    }
}