using System.Numerics;
using Raylib_cs;
using Serilog;
using VoxelSharp.API.Items;
using VoxelSharp.Core;
using VoxelSharp.Graphics;
using VoxelSharp.World;

namespace VoxelSharp.Player;

internal class InventoryUi(Inventory inventory)
{
    private readonly Inventory _inventory = inventory;
    private Inventory? _containerInventory;
    private ItemStack? _holding;
    
    public bool IsOpen { get; private set; }


    public void Open(Inventory? container = null)
    {
        IsOpen = true;
        _containerInventory = container;
        _holding = null;
        Raylib.EnableCursor();
    }

    public void Close(World.World world, Vector3 playerPos)
    {
        // Если в курсоре что-то осталось — вернуть в инвентарь или бросить в мир
        if (_holding is not null)
        {
            _inventory.TryAdd(_holding.Value, out var leftover);
            if (leftover is not null)
                world.ItemEntities.Add(new ItemEntity()
                {
                    Position = playerPos + new Vector3(0, 1.2f, 0),
                    Stack = leftover.Value,
                });
        }
        
        _holding = null;
        _containerInventory = null;
        IsOpen = false;
        Raylib.DisableCursor();
    }

    public void UpdateInput(FrameInput input, World.World world, Vector3 playerPos)
    {
        if (!IsOpen) return;

        if (input.LeftClick)
        {
            var mousePos = input.MousePosition;
            int slotIndex = GetSlotUnderCursor((int)mousePos.X, (int)mousePos.Y);
            if (slotIndex < 0) return;

            var current = _inventory[slotIndex];

            if (_holding is null)
            {
                if (current is null) return;
                
                _holding = current;
                _inventory.SetSlot(slotIndex, null);
            }
            else if (_holding is not null && current is null)
            {
                _inventory.SetSlot(slotIndex, _holding);
                _holding = null;
            }
            else if (_holding is not null && current is not null)
            {
                if (current.Value.ItemId == _holding.Value.ItemId)
                {
                    var def = ItemRegistry.GetDefinition(_holding.Value.ItemId);
                    int freeSpace = def.MaxStack - current.Value.Count;
                    int add = Math.Min(freeSpace, _holding.Value.Count);
                    _inventory.SetSlot(slotIndex, current.Value with { Count = current.Value.Count + add });
                    _holding = _holding.Value with { Count = _holding.Value.Count - add };
                    if (_holding.Value.Count == 0) _holding = null;
                }
                else
                {
                    _inventory.SetSlot(slotIndex, _holding);
                    _holding = current;
                }
            }
        }
    }

    
    
    private const int COLS = 9;
    private const int ROWS = 4;
    private const int slotSize = 48;
    private const int spacing = 4;
    private const int totalW = COLS * slotSize + (COLS - 1) * spacing;
    private const int totalH = ROWS * slotSize + (ROWS - 1) * spacing;
    private int startX, startY;
    
    public void Draw(int screenWidth, int screenHeight)
    {
        if (!IsOpen) return;
        
        // Обновление данных
        startX = (screenWidth - totalW) / 2;
        startY = (screenHeight - totalH) / 2;
        
        int hovered = GetSlotUnderCursor((int)Raylib.GetMousePosition().X, (int)Raylib.GetMousePosition().Y);
        
        // "Темный" фон под меню (полупрозрачный черный)
        Raylib.DrawRectangle(0, 0, screenWidth, screenHeight, new Color(0, 0, 0, 128));
        
        // Слоты
        for (int invIndex = 0; invIndex < _inventory.Size; invIndex++)
        {
            // Координаты 
            int col, row;
            if (invIndex < 9) { row = 3; col = invIndex; }
            else { row = (invIndex - 9) / 9; col = (invIndex - 9) % 9; }
            
            int x = startX + col * (slotSize + spacing);
            int y = startY + row * (slotSize + spacing);
            
            // Фон слота
            Raylib.DrawRectangle(x, y, slotSize, slotSize, new Color(40, 40, 40, 255));
            
            // Стак предметов
            var stack = _inventory[invIndex];
            if (stack is not null && ItemRegistry.TryGetDefinition(stack.Value.ItemId,  out var def))
            {
                var srcRect = TextureAtlas.GetPixelRectangle(def.Texture);
                var dstRect = new Rectangle(x + 4, y + 4, slotSize - 8, slotSize - 8);
                Raylib.DrawTexturePro(TextureAtlas.Texture, srcRect, dstRect,
                    Vector2.Zero, 0f, Color.White);
                
                if (stack.Value.Count > 1)
                    Raylib.DrawText(stack.Value.Count.ToString(), x + slotSize - 20, y + slotSize - 16,
                        12, Color.White);
            }
            
            // Рамка (hover - ярче)
            Color border = (invIndex == hovered) ? Color.White : new Color(80, 80, 80, 255);
            int borderW = (invIndex == hovered) ? 3 : 1;
            Raylib.DrawRectangleLinesEx(new Rectangle(x, y, slotSize, slotSize), borderW, border);
        }
        
        // Предмет в курсоре
        if (_holding is not null)
        {
            var mousePos = Raylib.GetMousePosition();
            var holdingDef = ItemRegistry.GetDefinition(_holding.Value.ItemId);
            var srcRect = TextureAtlas.GetPixelRectangle(holdingDef.Texture);
            var dstRect = new Rectangle(mousePos.X - 12, mousePos.Y - 12, 34, 34);
            Raylib.DrawTexturePro(TextureAtlas.Texture, srcRect, dstRect,
                Vector2.Zero, 0f, Color.White);
            if (_holding.Value.Count > 1)
                Raylib.DrawText(_holding.Value.Count.ToString(), (int)mousePos.X - 12, (int)mousePos.Y - 12,
                    12, Color.White);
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
        
        // Номер слота
        if (row == 3) return col;
        return 9 + row * 9 + col;
    }
}