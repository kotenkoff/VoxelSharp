using System.Numerics;
using Raylib_cs;
using VoxelSharp.API.Items;
using VoxelSharp.Core;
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

    public void HandleInput(FrameInput input, World.World world, Vector3 playerPos)
    {
        if (!IsOpen) return;

        if (input.EscPressed || input.MenuPressed)
        {
            Close(world, playerPos);
            return;
        }

        if (input.LeftClick)
        {
            var mousePos = input.MousePosition;
        }
    }

    public void Draw(int screenWidth, int screenHeight)
    {
        if (!IsOpen) return;
    }
}