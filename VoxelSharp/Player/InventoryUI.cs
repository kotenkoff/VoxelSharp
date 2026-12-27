using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Raylib_cs;
using Serilog;
using VoxelSharp.API.Core;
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
    private BlockPos? _containerPos;
    
    public bool IsOpen { get; private set; }


    public void Open(Inventory? container = null, BlockPos? containerPos = null)
    {
        IsOpen = true;
        _containerInventory = container;
        _containerPos = containerPos;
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
            var hit = GetSlotUnderCursor((int)mousePos.X, (int)mousePos.Y);
            if (hit is null) return;

            var current = hit.Value.Inventory[hit.Value.Index];
            bool isContainer = hit.Value.Inventory == _containerInventory;

            if (_holding is null)
            {
                if (current is null) return;
                
                _holding = current;
                hit.Value.Inventory.SetSlot(hit.Value.Index, null);
                
                if (_containerPos is not null)
                    world.ActivateBlock(_containerPos.Value);
            }
            else if (_holding is not null && current is null)
            {
                hit.Value.Inventory.SetSlot(hit.Value.Index, _holding);
                _holding = null;
                
                if (_containerPos is not null)
                    world.ActivateBlock(_containerPos.Value);
            }
            else if (_holding is not null && current is not null)
            {
                if (current.Value.ItemId == _holding.Value.ItemId && ItemRegistry.TryGetDefinition(_holding.Value.ItemId, out var def))
                {
                    int freeSpace = def.MaxStack - current.Value.Count;
                    int add = Math.Min(freeSpace, _holding.Value.Count);
                    hit.Value.Inventory.SetSlot(hit.Value.Index, current.Value with { Count = current.Value.Count + add });
                    _holding = _holding.Value with { Count = _holding.Value.Count - add };
                    if (_holding.Value.Count == 0) _holding = null;
                    
                    if (_containerPos is not null)
                        world.ActivateBlock(_containerPos.Value);
                }
                else
                {
                    hit.Value.Inventory.SetSlot(hit.Value.Index, _holding);
                    _holding = current;
                    
                    if (_containerPos is not null)
                        world.ActivateBlock(_containerPos.Value);
                }
            }
        }
    }

    
    private int totalH;
    private int startX, startY;
    private int containerRows;
    private int containerHeight;
    private int mainHeight;
    
    private const int COLS = 9;
    private const int slotSize = 48;
    private const int spacing = 4;
    private const int totalW = COLS * slotSize + (COLS - 1) * spacing;
    private const int gapContainer = 50;
    private const int gapHotbar = 25;
    
    public void Draw(int screenWidth, int screenHeight)
    {
        if (!IsOpen) return;
        
        // Обновление данных
        containerRows = _containerInventory is not null ? (_containerInventory.Size + COLS - 1) / COLS : 0;
        containerHeight = containerRows > 0 ? containerRows * (slotSize + spacing) - spacing : 0;
        mainHeight = 3 * (slotSize + spacing) - spacing;
        
        totalH = containerHeight
                 + (containerRows > 0 ? gapContainer : 0)
                 + mainHeight
                 + gapHotbar
                 + slotSize;
        
        startX = (screenWidth - totalW) / 2;
        startY = (screenHeight - totalH) / 2;
        
        var hovered = GetSlotUnderCursor(
            (int)Raylib.GetMousePosition().X, 
            (int)Raylib.GetMousePosition().Y);
        
        // Затемненный фон
        Raylib.DrawRectangle(0, 0, screenWidth, screenHeight, new Color(0, 0, 0, 128));
        
        // Контейнер (если есть) - сверху
        if (_containerInventory is not null)
        {
            for (int i = 0; i < _containerInventory.Size; i++)
            {
                int row = i / COLS;
                int col = i % COLS;
                int x = startX + col * (slotSize + spacing);
                int y = startY + row * (slotSize + spacing);

                bool isHovered = hovered is not null
                                 && hovered.Value.Inventory == _containerInventory
                                 && hovered.Value.Index == i;
                
                DrawSlot(_containerInventory[i], x, y, isHovered);
            }
        }
        
        // Основной инвентарь - середина
        int mainStartY = startY + containerHeight
                                + (containerRows > 0 ? gapContainer : 0);

        for (int i = 9; i < _inventory.Size; i++)
        {
            int localIdx = i - 9;
            int row = localIdx / COLS;
            int col = localIdx % COLS;
            int x = startX + col * (slotSize + spacing);
            int y = mainStartY + row * (slotSize + spacing);

            bool isHovered = hovered is not null
                             && hovered.Value.Inventory == _inventory
                             && hovered.Value.Index == i;
            
            DrawSlot(_inventory[i], x, y, isHovered);
        }
        
        // Хотбар - снизу
        int hotbarStartY = mainStartY + mainHeight + gapHotbar;

        for (int i = 0; i < 9; i++)
        {
            int x = startX + i * (slotSize + spacing);
            int y = hotbarStartY;

            bool isHovered = hovered is not null
                             && hovered.Value.Inventory == _inventory
                             && hovered.Value.Index == i;
            
            DrawSlot(_inventory[i], x, y, isHovered);
        }
        
        // Предмет в курсоре
        if (_holding is not null)
        {
            var mousePos = Raylib.GetMousePosition();
            if (ItemRegistry.TryGetDefinition(_holding.Value.ItemId, out var def))
            {
                var srcRect = TextureAtlas.GetPixelRectangle(def.Texture);
                var dstRect = new Rectangle(mousePos.X - 12, mousePos.Y - 12, 34, 34);
                Raylib.DrawTexturePro(TextureAtlas.Texture, srcRect, dstRect,
                    Vector2.Zero, 0f, Color.White);
                
                if (_holding.Value.Count > 1)
                    Raylib.DrawText(_holding.Value.Count.ToString(),
                        (int)mousePos.X - 12, (int)mousePos.Y - 12, 12, Color.White);
            }
        }
    }

    private void DrawSlot(ItemStack? stack, int x, int y, bool hovered)
    {
        Raylib.DrawRectangle(x, y, slotSize, slotSize, new Color(40, 40, 40, 255));

        if (stack is not null && ItemRegistry.TryGetDefinition(stack.Value.ItemId, out var def))
        {
            var srcRect = TextureAtlas.GetPixelRectangle(def.Texture);
            var dstRect = new Rectangle(x + 4, y + 4, slotSize - 8, slotSize - 8);
            Raylib.DrawTexturePro(TextureAtlas.Texture, srcRect, dstRect,
                Vector2.Zero, 0f, Color.White);
            
            if (stack.Value.Count > 1)
                Raylib.DrawText(stack.Value.Count.ToString(),
                    x + slotSize - 20, y + slotSize - 16, 12, Color.White);
        }

        Color border = hovered ? Color.White : new Color(80, 80, 80, 255);
        int borderW = hovered ? 3 : 1;
        Raylib.DrawRectangleLinesEx(new Rectangle(x, y, slotSize, slotSize), borderW, border);
    }
    
    private SlotHit? GetSlotUnderCursor(int mx, int my)
    {
        // Перевод координат мыши в координаты внутри сетки
        int relX = mx - startX;
        int relY = my - startY;
        if (relX < 0 || relY < 0) return null;    // Если курсор левее/выше сетки
        if (relX >= totalW) return null;
    
        // Определение столбца/строки
        int step = slotSize + spacing;
        int col = relX / step;
        int inSlotX = relX % step;
        if (inSlotX >= slotSize) return null;   // Промежуток между колонками
        
        // Контейнер
        if (relY < containerHeight)
        {
            if (_containerInventory == null) return null;
            
            int row = relY / step;
            int inSlotY = relY % step;
            if (inSlotY >= slotSize) return null;   // Промежуток между строками

            int idx = row * COLS + col;
            if (idx >= _containerInventory.Size) return null;   // Пустая ячейка в последнем ряду 
            
            return new SlotHit(_containerInventory, idx);
        }
        
        relY -= containerHeight;
        if (containerRows > 0)
        {
            if (relY < gapContainer) return null;   // В отступе
            relY -= gapContainer;
        }
        
        // Основной инвентарь
        if (relY < mainHeight)
        {
            int row = relY / step;
            int inSlotY = relY % step;
            if (inSlotY >= slotSize) return null;
            
            return new SlotHit(_inventory, 9 + row * COLS + col);
        }

        relY -= mainHeight;
        if (relY < gapHotbar) return null;      // В отступе
        relY -= gapHotbar;
        
        // Хотбар
        if (relY < slotSize) return new SlotHit(_inventory, col);

        return null;
    }
    
    
    private readonly record struct SlotHit(Inventory Inventory, int Index);
}