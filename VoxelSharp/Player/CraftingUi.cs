using System.Numerics;
using Raylib_cs;
using VoxelSharp.API.Core;
using VoxelSharp.API.Items;
using VoxelSharp.API.Recipes;
using VoxelSharp.Core;
using VoxelSharp.Graphics;
using VoxelSharp.Helpers;
using VoxelSharp.World;

namespace VoxelSharp.Player;

internal class CraftingUi(Inventory playerInventory, CraftingGrid playerGrid)
{
    private CraftingGrid? _otherGrid;
    private ItemStack? _holding;

    private RecipeMatch? _currentMatch;
    
    public bool IsOpen { get; private set; }

    public void Open(CraftingGrid? otherGrid = null)
    {
        IsOpen = true;
        _otherGrid = otherGrid;
        _holding = null;
        Raylib.EnableCursor();
    }

    public void Close(World.World world, Vector3 playerPos)
    {
        // Вернуть holding в инвентарь
        if (_holding is not null)
            ReturnToInventoryOrWorld(world, playerPos, _holding.Value);
        
        // Выбросить содержимое сетки крафта (как в Minecraft)
        var activeGrid = _otherGrid ?? playerGrid;
        for (int i = 0; i < activeGrid.Size; i++)
        {
            var stack = activeGrid[i];
            if (stack is null) continue;
            ReturnToInventoryOrWorld(world, playerPos, stack.Value);
            activeGrid[i] = null;
        }
        
        _holding = null;
        _otherGrid = null;
        IsOpen = false;
        Raylib.DisableCursor();
    }
    
    private void ReturnToInventoryOrWorld(World.World world, Vector3 playerPos, ItemStack stack)
    {
        playerInventory.TryAdd(stack, out var leftover);
        if (leftover is not null)
            world.ItemEntities.Add(new ItemEntity
            {
                Position = playerPos + new Vector3(0, 1.2f, 0),
                Stack = leftover.Value,
            });
    }

    // ─── ПОЛЯ РАСКЛАДКИ ───
    private int totalH;
    private int startX, startY;
    private int mainHeight;
    private int craftSide;
    private int craftHeight;
    private int craftWidth;
    private int resultSlotX, resultSlotY;
    
    private const int COLS = 9;
    private const int slotSize = 48;
    private const int spacing = 4;
    private const int totalW = COLS * slotSize + (COLS - 1) * spacing;
    private const int gapHotbar = 25;
    private const int gapCraft = 16;
    private const int gapArrow = 8;
    private const int arrowWidth = 24;

    // ─── ВВОД ───
    public void UpdateInput(FrameInput input, World.World world, Vector3 playerPos)
    {
        if (!IsOpen) return;
        
        if (!input.LeftClick) return;
        
        var mousePos = input.MousePosition;
        var hit = GetSlotUnderCursor((int)mousePos.X, (int)mousePos.Y);
        if (hit is null) return;
        
        var activeGrid = _otherGrid ?? playerGrid;
        
        switch (hit.Value.Zone)
        {
            case SlotZone.CraftGrid:
                HandleGridClick(activeGrid, hit.Value.Index);
                break;
            
            case SlotZone.PlayerInventory:
                HandleGridClick(playerInventory, hit.Value.Index);
                break;
            
            case SlotZone.CraftResult:
                HandleResultClick(activeGrid);
                break;
        }
    }
    
    private void HandleGridClick(Inventory grid, int index)
    {
        var current = grid[index];
        
        if (_holding is null)
        {
            if (current is null) return;
            _holding = current;
            grid.SetSlot(index, null);
        }
        else if (current is null)
        {
            grid.SetSlot(index, _holding);
            _holding = null;
        }
        else if (current.Value.ItemId == _holding.Value.ItemId 
                 && ItemRegistry.TryGetDefinition(_holding.Value.ItemId, out var def))
        {
            int freeSpace = def.MaxStack - current.Value.Count;
            int add = Math.Min(freeSpace, _holding.Value.Count);
            grid.SetSlot(index, current.Value with { Count = current.Value.Count + add });
            _holding = _holding.Value with { Count = _holding.Value.Count - add };
            if (_holding.Value.Count == 0) _holding = null;
        }
        else
        {
            grid.SetSlot(index, _holding);
            _holding = current;
        }
    }
    
    // Перегрузка для CraftingGrid (не Inventory) — та же логика, другой тип
    private void HandleGridClick(CraftingGrid grid, int index)
    {
        var current = grid[index];
        
        if (_holding is null)
        {
            if (current is null) return;
            _holding = current;
            grid[index] = null;
        }
        else if (current is null)
        {
            grid[index] = _holding;
            _holding = null;
        }
        else if (current.Value.ItemId == _holding.Value.ItemId 
                 && ItemRegistry.TryGetDefinition(_holding.Value.ItemId, out var def))
        {
            int freeSpace = def.MaxStack - current.Value.Count;
            int add = Math.Min(freeSpace, _holding.Value.Count);
            grid[index] = current.Value with { Count = current.Value.Count + add };
            _holding = _holding.Value with { Count = _holding.Value.Count - add };
            if (_holding.Value.Count == 0) _holding = null;
        }
        else
        {
            grid[index] = _holding;
            _holding = current;
        }
        
        _currentMatch = RecipeRegistry.FindMatch(grid);
    }
    
    private void HandleResultClick(CraftingGrid activeGrid)
    {
        if (_holding is not null) return;   // нельзя класть в слот результата
        
        _currentMatch = RecipeRegistry.FindMatch(activeGrid);
        if (_currentMatch is null) return;
        
        _holding = _currentMatch.Result;
        activeGrid.ConsumeSlots(_currentMatch.ConsumedIndices);
    }

    // ─── РИСОВКА ───
    public void Draw(int screenWidth, int screenHeight)
    {
        if (!IsOpen) return;
        
        var activeGrid = _otherGrid ?? playerGrid;
        
        craftSide = activeGrid.Width;
        craftHeight = craftSide * (slotSize + spacing) - spacing;
        craftWidth = craftSide * (slotSize + spacing) - spacing;
        mainHeight = 3 * (slotSize + spacing) - spacing;
        
        totalH = craftHeight + gapCraft + mainHeight + gapHotbar + slotSize;
        
        startX = (screenWidth - totalW) / 2;
        startY = (screenHeight - totalH) / 2;
        
        resultSlotX = startX + craftWidth + gapArrow + arrowWidth + gapArrow;
        resultSlotY = startY + (craftHeight - slotSize) / 2;
        
        // Hover
        var hovered = GetSlotUnderCursor(
            (int)Raylib.GetMousePosition().X, 
            (int)Raylib.GetMousePosition().Y);
        
        Raylib.DrawRectangle(0, 0, screenWidth, screenHeight, new Color(0, 0, 0, 128));
        
        // Зона 1: сетка крафта
        for (int i = 0; i < activeGrid.Size; i++)
        {
            int row = i / craftSide;
            int col = i % craftSide;
            int x = startX + col * (slotSize + spacing);
            int y = startY + row * (slotSize + spacing);
            
            bool isHovered = hovered is not null 
                && hovered.Value.Zone == SlotZone.CraftGrid 
                && hovered.Value.Index == i;
            
            UiHelpers.DrawSlot(activeGrid[i], x, y, isHovered, slotSize);
        }
        
        // Зона 1b: слот результата
        bool resultHovered = hovered is not null && hovered.Value.Zone == SlotZone.CraftResult;
        UiHelpers.DrawSlot(_currentMatch?.Result, resultSlotX, resultSlotY, resultHovered, slotSize);
        
        // Зона 2: основной инвентарь
        int mainStartY = startY + craftHeight + gapCraft;
        for (int i = 9; i < playerInventory.Size; i++)
        {
            int localIdx = i - 9;
            int row = localIdx / COLS;
            int col = localIdx % COLS;
            int x = startX + col * (slotSize + spacing);
            int y = mainStartY + row * (slotSize + spacing);
            
            bool isHovered = hovered is not null 
                && hovered.Value.Zone == SlotZone.PlayerInventory 
                && hovered.Value.Index == i;
            
            UiHelpers.DrawSlot(playerInventory[i], x, y, isHovered, slotSize);
        }
        
        // Зона 3: хотбар
        int hotbarStartY = mainStartY + mainHeight + gapHotbar;
        for (int i = 0; i < 9; i++)
        {
            int x = startX + i * (slotSize + spacing);
            int y = hotbarStartY;
            
            bool isHovered = hovered is not null 
                && hovered.Value.Zone == SlotZone.PlayerInventory 
                && hovered.Value.Index == i;
            
            UiHelpers.DrawSlot(playerInventory[i], x, y, isHovered, slotSize);
        }
        
        // Holding в курсоре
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
    
    // ─── ОПРЕДЕЛЕНИЕ СЛОТА ПОД КУРСОРОМ ───
    private SlotHit? GetSlotUnderCursor(int mx, int my)
    {
        var activeGrid = _otherGrid ?? playerGrid;
        int step = slotSize + spacing;
        
        // Слот результата — отдельный прямоугольник (проверяем первым)
        if (mx >= resultSlotX && mx < resultSlotX + slotSize 
            && my >= resultSlotY && my < resultSlotY + slotSize)
            return new SlotHit(SlotZone.CraftResult, 0);
        
        int relX = mx - startX;
        int relY = my - startY;
        if (relX < 0 || relY < 0 || relX >= totalW) return null;
        
        int col = relX / step;
        int inSlotX = relX % step;
        if (inSlotX >= slotSize) return null;
        
        // Зона 1: сетка крафта
        if (relY < craftHeight)
        {
            int row = relY / step;
            int inSlotY = relY % step;
            if (inSlotY >= slotSize) return null;
            
            if (col >= craftSide || row >= craftSide) return null;
            
            int idx = row * craftSide + col;
            if (idx >= activeGrid.Size) return null;
            
            return new SlotHit(SlotZone.CraftGrid, idx);
        }
        
        relY -= craftHeight;
        if (relY < gapCraft) return null;
        relY -= gapCraft;
        
        // Зона 2: основной инвентарь
        if (relY < mainHeight)
        {
            int row = relY / step;
            int inSlotY = relY % step;
            if (inSlotY >= slotSize) return null;
            
            if (col >= COLS) return null;
            
            return new SlotHit(SlotZone.PlayerInventory, 9 + row * COLS + col);
        }
        
        relY -= mainHeight;
        if (relY < gapHotbar) return null;
        relY -= gapHotbar;
        
        // Зона 3: хотбар
        if (relY < slotSize)
        {
            if (col >= COLS) return null;
            return new SlotHit(SlotZone.PlayerInventory, col);
        }
        
        return null;
    }
    
    private readonly record struct SlotHit(SlotZone Zone, int Index);
    
    private enum SlotZone
    {
        CraftGrid,
        CraftResult,
        PlayerInventory,
    }
}