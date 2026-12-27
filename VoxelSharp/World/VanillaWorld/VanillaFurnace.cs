using Serilog;
using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Items;
using VoxelSharp.API.World;

namespace VoxelSharp.World.VanillaWorld;

public class VanillaFurnaceData : ITickingBlockData
{
    public Inventory Inventory { get; } = new(3);
    public float BurnTime;
    public float CookProgress;

    public const float MaxCookTime = 10f;
    
    public void Write(BinaryWriter writer)
    {
    }

    public void Read(BinaryReader reader)
    {
    }

    public bool OnTick(IWorldAccess world, BlockPos pos, float dt)
    {
        if (BurnTime <= 0 && CookProgress == 0 && Inventory[1] is null)
            return false;
        
        if (BurnTime <= 0 && Inventory[0] is not null && Inventory[1] is not null && Inventory[1]!.Value.ItemId == Vanilla.BlockWood)
        {
            Inventory.ConsumeOne(1);
            BurnTime = 10f;
        }
        else if (BurnTime > 0 && Inventory[0] is not null)
        {
            CookProgress += dt;
            if (CookProgress >= MaxCookTime)
            {
                Inventory.AddOne(2, Vanilla.BlockDirty);
                CookProgress = 0f;
            }
        }
        BurnTime -= dt;
        
        return true;
    }
}

public class VanillaFurnaceContainer : IBlockContainer
{
    public Inventory GetInventory(IWorldAccess world, BlockPos pos)
    {
        if (world.TryGetBlockData(pos, out VanillaFurnaceData data))
            return data.Inventory;
        throw new InvalidOperationException($"No furnace data found for {pos}");
    }
}