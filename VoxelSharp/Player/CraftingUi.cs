using System.Numerics;
using Raylib_cs;
using VoxelSharp.API.Core;
using VoxelSharp.API.Items;
using VoxelSharp.API.Recipes;
using VoxelSharp.Graphics;
using VoxelSharp.Helpers;
using VoxelSharp.World;

namespace VoxelSharp.Player;

internal class CraftingUi(Inventory playerInventory, CraftingGrid playerGrid)
{
    private CraftingGrid? _otherGrid;
    private ItemStack? _holding;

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
        // Если в курсоре что-то осталось — вернуть в инвентарь или бросить в мир
        if (_holding is not null)
        {
            playerInventory.TryAdd(_holding.Value, out var leftover);
            if (leftover is not null)
                world.ItemEntities.Add(new ItemEntity()
                {
                    Position = playerPos + new Vector3(0, 1.2f, 0),
                    Stack = leftover.Value,
                });
        }

        _holding = null;
        IsOpen = false;
        Raylib.DisableCursor();
    }


    private int _totalH;
    private int _startX, _startY;
    private int _mainHeight;
    private int _craftSide;
    private int _craftHeight;
    private int _craftWidth;
    private int _resultSlotX, _resultSlotY;

    private const int COLS = 9;
    private const int slotSize = 48;
    private const int spacing = 4;
    private const int totalW = COLS * slotSize + (COLS - 1) * spacing;
    private const int gapHotbar = 25;
    private const int gapCraft = 16; // между зоной крафта и инвентарём
    private const int gapArrow = 8; // между 3x3 и стрелкой
    private const int arrowWidth = 24; // ширина стрелки (визуал — потом)

    public void Draw(int screenWidth, int screenHeight)
    {
        if (!IsOpen) return;

        // Активная сетка: верстак (если открыт через блок) или личная 3x3
        var activeGrid = _otherGrid ?? playerGrid;

        // Размеры зоны крафта (квадратная сетка)
        _craftSide = activeGrid.Width;
        _craftHeight = _craftSide * (slotSize + spacing) - spacing;
        _craftWidth = _craftSide * (slotSize + spacing) - spacing;
        _mainHeight = 3 * (slotSize + spacing) - spacing;

        _totalH = _craftHeight + gapCraft + _mainHeight + gapHotbar + slotSize;

        _startX = (screenWidth - totalW) / 2;
        _startY = (screenHeight - _totalH) / 2;

        // Слот результата — справа от 3x3, по центру по вертикали
        _resultSlotX = _startX + _craftWidth + gapArrow + arrowWidth + gapArrow;
        _resultSlotY = _startY + (_craftHeight - slotSize) / 2;

        // Затемнение
        Raylib.DrawRectangle(0, 0, screenWidth, screenHeight, new Color(0, 0, 0, 128));

        // ─── ЗОНА 1: сетка крафта ───
        for (int i = 0; i < activeGrid.Size; i++)
        {
            int row = i / _craftSide;
            int col = i % _craftSide;
            int x = _startX + col * (slotSize + spacing);
            int y = _startY + row * (slotSize + spacing);

            UiHelpers.DrawSlot(activeGrid[i], x, y, false, slotSize);
        }

        // ─── ЗОНА 1b: слот результата ───
        var match = RecipeRegistry.FindMatch(activeGrid);
        UiHelpers.DrawSlot(match?.Result, _resultSlotX, _resultSlotY, false, slotSize);

        // ─── ЗОНА 2: основной инвентарь (9..35) ───
        int mainStartY = _startY + _craftHeight + gapCraft;
        for (int i = 9; i < playerInventory.Size; i++)
        {
            int localIdx = i - 9;
            int row = localIdx / COLS;
            int col = localIdx % COLS;
            int x = _startX + col * (slotSize + spacing);
            int y = mainStartY + row * (slotSize + spacing);

            UiHelpers.DrawSlot(playerInventory[i], x, y, false, slotSize);
        }

        // ─── ЗОНА 3: хотбар ───
        int hotbarStartY = mainStartY + _mainHeight + gapHotbar;
        for (int i = 0; i < 9; i++)
        {
            int x = _startX + i * (slotSize + spacing);
            int y = hotbarStartY;
            UiHelpers.DrawSlot(playerInventory[i], x, y, false, slotSize);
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
}