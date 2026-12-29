using System.Collections.Concurrent;
using System.Numerics;
using Raylib_cs;
using Serilog;
//using Serilog;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Items;
using VoxelSharp.API.Recipes;
using VoxelSharp.Core;
using VoxelSharp.Graphics;
using VoxelSharp.World;
using VoxelSharp.World.VanillaWorld;

namespace VoxelSharp.Player;

internal class Player
{
    public Vector3 Position;
    public Vector3 Velocity;

    public const float Width = 0.6f;
    public const float Height = 1.8f;

    public bool IsGrounded;


    private float _lastGroundedTime = -999f;
    private float _lastJumpPressTime = -999f;
    private float _elapsed = 0.0f;

    private RaycastResult _currentHit;
    public ref readonly RaycastResult CurrentHit => ref _currentHit;


    private Inventory _inventory = new(36);
    private int _selectedSlot;

    private CraftingGrid _craftingGrid = new(3, 3);
    
    private CreativeMenu _creativeMenu = new();
    private InventoryUi _inventoryUi;
    private CraftingUi _craftingUi;
    public bool AnyUiOpen => _creativeMenu.IsOpen || _inventoryUi.IsOpen || _craftingUi.IsOpen;
    
    public Camera3D Camera = new()
    {
        FovY = 90f,
        Position = Vector3.Zero,
        Projection = CameraProjection.Perspective,
        Target = new Vector3(0f, 0f, -1f),
        Up = Vector3.UnitY,
    };
    private bool _canLook = true;

    private BlockPos? _miningTarget;
    private float _miningProgress;
    private float _breakTime;
    private bool _newBlock;
    private bool _canDrop;

    private GameMode _mode = GameMode.Creative;


    public Player()
    {
        _inventoryUi = new InventoryUi(_inventory);
        _craftingUi = new CraftingUi(_inventory, _craftingGrid);
    }
    

    public void Update(World.World world, float dt, FrameInput input)
    {
        // Обработка ввода
        if (input.EscPressed)
        {
            if (_inventoryUi.IsOpen) _inventoryUi.Close(world, Position);
            else if (_creativeMenu.IsOpen) _creativeMenu.Close();
            else if (_craftingUi.IsOpen) _craftingUi.Close(world, Position);
        }
        else if (input.MenuPressed)
        {
            if (_inventoryUi.IsOpen) _inventoryUi.Close(world, Position);
            else if (_creativeMenu.IsOpen) _creativeMenu.Close();
            else if (_craftingUi.IsOpen) _craftingUi.Close(world, Position);
            else _inventoryUi.Open();   // только инвентарь игрока
        }
        else if (input.CreativeMenuPressed && _mode == GameMode.Creative)
        {
            if (_creativeMenu.IsOpen) _creativeMenu.Close();
            else if (!AnyUiOpen) _creativeMenu.Open();
        }
        else if (input.CraftedMenuPressed)
        {
            if (_craftingUi.IsOpen) _craftingUi.Close(world, Position);
            else if (!AnyUiOpen) _craftingUi.Open();
        }
        else if (input.F4)
            _mode = _mode == GameMode.Creative ? GameMode.Survival : GameMode.Creative;
        
        
        _creativeMenu.UpdateInput((int)input.MousePosition.X, (int)input.MousePosition.Y,
            ref _selectedSlot, _inventory);
        _inventoryUi.UpdateInput(input, world, Position);
        _craftingUi.UpdateInput(input, world, Position);
        
        IsGrounded = false;

        Vector3 forward = CameraController.GetDirection(ref Camera);
        forward.Y = 0;
        forward = Vector3.Normalize(forward);
        Vector3 right = Vector3.Cross(forward, Vector3.UnitY);

        float speed = 7f;

        Vector3 wishDir = Vector3.Zero;

        if (!AnyUiOpen)
        {
            if (input.W) wishDir.Z += 1f;
            if (input.S) wishDir.Z -= 1f;
            if (input.D) wishDir.X += 1f;
            if (input.A) wishDir.X -= 1f;
            if (input.LeftShift) speed *= 1.5f;
            _canLook = true;
        }
        else
        {
            _canLook = false;
        }

        wishDir = (forward * wishDir.Z) + (right * wishDir.X);
        if (wishDir != Vector3.Zero) wishDir = Vector3.Normalize(wishDir);

        Velocity.X = wishDir.X * speed;
        Velocity.Z = wishDir.Z * speed;
        
        Velocity.Y -= Physics.GRAVITY * dt;

        _elapsed += dt;
        if (input.SpacePressed)
            _lastJumpPressTime = _elapsed;

        if (_elapsed - _lastJumpPressTime < .1f && _elapsed - _lastGroundedTime < .1f)
        {
            Velocity.Y = 5f;
            _lastJumpPressTime = -999f;
        }
        
        Vector3 delta = Velocity * dt;
        MoveSwept(world, delta);

        if (IsGrounded)
            _lastGroundedTime = _elapsed;
        
        Camera.Position = Position + new Vector3(0, 1.62f, 0);
        CameraController.UpdateCamera(ref Camera, input, _canLook);


        world.ItemEntities.RemoveAll(item =>
        {
            if (Aabb.Intersects(GetAabb(), item.GetAabb()))
            {
                _inventory.TryAdd(item.Stack, out var leftover);
                if (leftover is null)
                {
                    return true;
                }
                item.Stack = leftover.Value;
            }
            return false;
        });

        
    }

    public void UpdateRaycast(World.World world, float dt, FrameInput input)
    {
        if (AnyUiOpen) return;
        
        Vector3 rayOrigin = Camera.Position;
        Vector3 rayDir = CameraController.GetDirection(ref Camera);
        
        _currentHit = Raycaster.Raycast(world, rayOrigin, rayDir);

        BlockDefinition? blockDef = null;
        
        if (_currentHit.IsHit)
            blockDef = BlockRegistry.GetDefinition(world.GetBlock(_currentHit.ToBlockPos()));
        
        if (input.LeftClick)
        {
            if (_mode == GameMode.Survival)
            {
                _miningTarget = null;
                _miningProgress = 0f;
                _newBlock = true;
            }
            else
                world.SetBlock(_currentHit.ToBlockPos(), VanillaBlocks.BlockAir);
        }
        
        if (input.LeftClickHeld && _mode == GameMode.Survival)
        {
            if (_currentHit.IsHit)
            {
                if (_newBlock)
                {
                    float toolSpeed = 1f;
                    Identifier? toolType = null;

                    var heldItem = _inventory[_selectedSlot];
                    if (heldItem is not null && ItemRegistry.TryGetDefinition(heldItem.Value.ItemId, out var itemDef))
                    {
                        toolSpeed = itemDef.MiningSpeed;
                        toolType = itemDef.ToolType;
                    }

                    float effectiveSpeed = toolSpeed;
                    if (blockDef!.PreferredToolType is not null && toolType != blockDef.PreferredToolType)
                        effectiveSpeed *= 0.3f;     // Не подходящий инструмент - штраф 70%

                    _breakTime = blockDef.Hardness / effectiveSpeed;
                    _canDrop = toolSpeed >= blockDef.MinMiningSpeed;
                }
                
                if (_miningTarget == _currentHit.ToBlockPos())
                    _miningProgress += dt / _breakTime;
                else
                {
                    _miningTarget = _currentHit.ToBlockPos();
                    _miningProgress = 0;
                    _newBlock = true;
                }
                
                if (_miningProgress >= 1f)
                    world.SetBlock(_currentHit.ToBlockPos(), VanillaBlocks.BlockAir, _canDrop);
            }
            else
            {
                _miningTarget = null;
                _miningProgress = 0f;
                _newBlock = true;
            }
        }
        
        if (input.RightClick)
        {
            if (_currentHit.IsHit && blockDef!.Container is not null)
            {
                var containerInv = blockDef.Container.GetInventory(world, _currentHit.ToBlockPos());
                _inventoryUi.Open(containerInv, _currentHit.ToBlockPos());
                return;
            }
                
            if (_currentHit.IsHit && !input.LeftControl && blockDef!.OnInteract is not null)
            {
                blockDef.OnInteract.OnInteract(world, new BlockPos(_currentHit.X, _currentHit.Y, _currentHit.Z));
                return;
            }
                
            var stack = _inventory[_selectedSlot];
            if (stack is null) return;

            var itemDef = ItemRegistry.GetDefinition(stack.Value.ItemId);

            if (itemDef.ToolType is not null && _currentHit.IsHit && itemDef.OnUseOnBlock is not null)
            {
                var args = new ItemUseArgs()
                {
                    World = world,
                    ItemId = stack.Value.ItemId,
                    IsSneaking = input.LeftControl,
                    Stack = stack.Value,
                    TargetBlock = _currentHit.ToBlockPos(),
                    TargetNormal = _currentHit.NormalToVec3()
                };

                var result = itemDef.OnUseOnBlock.OnUseOnBlock(args);

                if (result != ItemUseResult.Pass && args.ConsumeItem && _mode == GameMode.Survival)
                {
                    _inventory.ConsumeOne(_selectedSlot);
                    return;
                }
            }
            
            if (itemDef.ToolType is not null && !_currentHit.IsHit && itemDef.OnUse is not null)
            {
                var args = new ItemUseArgs()
                {
                    World = world,
                    ItemId = stack.Value.ItemId,
                    IsSneaking = input.LeftControl,
                    Stack = stack.Value
                };
                var result = itemDef.OnUse.OnUse(args);

                if (result != ItemUseResult.Pass && args.ConsumeItem && _mode == GameMode.Survival)
                {
                    _inventory.ConsumeOne(_selectedSlot);
                    return;
                }
            }
            
            int px = _currentHit.X + _currentHit.NormalX;
            int py = _currentHit.Y + _currentHit.NormalY;
            int pz = _currentHit.Z + _currentHit.NormalZ;
                
            var blockAabb = Aabb.GetBlockAabb(px, py, pz);
                
            if (Aabb.Intersects(blockAabb, GetAabb())) return;
            if (itemDef.PlacesBlock is null) return;

            world.SetBlock(px, py, pz, itemDef.PlacesBlock.Value);
            if (_mode != GameMode.Creative) _inventory.ConsumeOne(_selectedSlot);
        }
    }

    public void UpdateHotbarInput(FrameInput input)
    {
        if (AnyUiOpen) return;
        
        if (input.One) _selectedSlot = 0;
        if (input.Two) _selectedSlot = 1;
        if (input.Three) _selectedSlot = 2;
        if (input.Four) _selectedSlot = 3;
        if (input.Five) _selectedSlot = 4;
        if (input.Six) _selectedSlot = 5;
        if (input.Seven) _selectedSlot = 6;
        if (input.Eight) _selectedSlot = 7;
        if (input.Nine) _selectedSlot = 8;
        
        // Колесо мыши — циклично
        int wheel = (int)Raylib.GetMouseWheelMove();
        if (wheel != 0)
            _selectedSlot = (byte)((_selectedSlot - wheel + 9) % 9);
    }

    public void UpdateCamForRender()
    {
        var dir = CameraController.GetDirection(ref Camera);
        Camera.Position = Position + new Vector3(0, 1.62f, 0);
        Camera.Target = Camera.Position + dir;
    }
    
    
    public void DrawSelection()
    {
        if (!_currentHit.IsHit) return;
        
        Rlgl.SetLineWidth(2.0f);
        Raylib.DrawCubeWires(new Vector3(_currentHit.X + 0.5f, _currentHit.Y + 0.5f, _currentHit.Z + 0.5f),
                1.001f, 1.001f, 1.001f, Color.Black);
    }

    public void DrawHotbar(int screenWidth, int screenHeight)
    {
        if (_inventoryUi.IsOpen) return;
        
        const int slotSize = 48;
        const int spacing = 4;
        const int padding = 10;
        const int totalW = 9 * slotSize + 8 * spacing;
        
        int startX = (screenWidth - totalW) / 2;
        int startY = screenHeight - slotSize - padding;

        for (int i = 0; i < 9; i++)
        {
            int x = startX + i * (slotSize + spacing);
            int y = startY;
            
            // Фон слота (полупрозрачный черный)
            Raylib.DrawRectangle(x, y, slotSize, slotSize, new Color(0, 0, 0, 128));
            
            // Рамка: Активный - белая 3px, остальные - серая 1px
            bool selected = i == _selectedSlot;
            Color borderColor = selected ? Color.White : new Color(80, 80, 80, 255);
            Raylib.DrawRectangleLinesEx(new Rectangle(x, y, slotSize, slotSize),
                selected ? 3 : 1, borderColor);
            
            
            var stack = _inventory[i];
            if (stack is null) continue;

            if (!ItemRegistry.TryGetDefinition(stack.Value.ItemId, out var itemDef)) continue;
            var srcRect = TextureAtlas.GetPixelRectangle(itemDef.Texture);
            var dstRect = new Rectangle(x + 4, y + 4, slotSize - 8, slotSize - 8);  // с отступом 4px

            Raylib.DrawTexturePro(TextureAtlas.Texture, srcRect, dstRect, Vector2.Zero, 
                0.0f, Color.White);
            
            // Номер слота [1..9]
            Raylib.DrawText((i + 1).ToString(), x + 3, y + 2, 12, Color.White);
            
            // Количество в углу слота
            if (stack.Value.Count > 1)
                Raylib.DrawText(stack.Value.Count.ToString(), x + slotSize - 20, y + slotSize - 16,
                    12, Color.White);
        }
    }

    public void DrawUi(int screenWidth, int screenHeight)
    {
        _creativeMenu.Draw(screenWidth, screenHeight);
        _inventoryUi.Draw(screenWidth, screenHeight);
        _craftingUi.Draw(screenWidth, screenHeight);
    }
    
    
    public void MoveWithCollision(World.World world, Vector3 delta)
    {
        // X
        if (delta.X != 0)
        {
           Position.X += delta.X;
           if (Physics.IsCollidesWithWorld(world, GetAabb()))
           {
               Position.X -= delta.X;
               Velocity.X = 0;
           }
        }
        
        // Y (гравитация и прыжки)
        if (delta.Y != 0)
        {
            Position.Y += delta.Y;
            if (Physics.IsCollidesWithWorld(world, GetAabb()))
            {
                Position.Y -= delta.Y;
                Velocity.Y = 0;
                // Если падали вниз - значит, стоим на земле
                if (delta.Y < 0) IsGrounded = true;
            }
        }
        
        // Z
        if (delta.Z != 0)
        {
            Position.Z += delta.Z;
            if (Physics.IsCollidesWithWorld(world, GetAabb()))
            {
                Position.Z -= delta.Z;
                Velocity.Z = 0;
            }
        }
    }

    private const float MAX_STEP = 0.2f;
    public void MoveSwept(World.World world, Vector3 delta)
    {
        int steps = (int)MathF.Ceiling(MathF.Max(MathF.Abs(delta.X), Math.Max(MathF.Abs(delta.Y), MathF.Abs(delta.Z))) / MAX_STEP);
        if (steps < 1) steps = 1;
        
        Vector3 step = delta / steps;
        for (int i = 0; i < steps; i++)
            MoveWithCollision(world, step);
    }
    
    /// <summary>Возвращает <see cref="Aabb"/> коллизии игрока.</summary>
    /// <returns><see cref="Aabb"/> коллизии игрока.</returns>
    public Aabb GetAabb()
    {
        return new Aabb(
            new Vector3(Position.X - Width / 2, Position.Y, Position.Z - Width / 2),
            new Vector3(Position.X + Width / 2, Position.Y + Height, Position.Z + Width / 2)
        );
    }
}

internal enum GameMode
{
    Survival,
    Creative
}