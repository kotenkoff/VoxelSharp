using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;
using VoxelSharp.API.Items;

namespace VoxelSharp.API.Helpers;

public static class BlockItems
{
    public static void RegisterSimple(string id, string texture) => 
        RegisterSimple(Identifier.Parse(id), Identifier.Parse(texture));
    public static void RegisterSimple(Identifier id, string texture) =>
        RegisterSimple(id, Identifier.Parse(texture));

    public static void RegisterSimple(Identifier id, Identifier texture)
    {
        BlockRegistry.Register(new BlockDefinition(id, TexturesIds.Uniform(texture))
        {
            DropsItem = id
        });
        ItemRegistry.Register(new ItemDefinition(id, texture)
        {
            PlacesBlock = id,
            MaxStack = 64
        });
    }
    
    
    public static void RegisterSided(string id, string top, string bottom, string side) =>
        RegisterSided(Identifier.Parse(id), Identifier.Parse(top), Identifier.Parse(bottom),
            Identifier.Parse(side));

    public static void RegisterSided(Identifier id, Identifier top, Identifier bottom, Identifier side)
    {
        BlockRegistry.Register(new BlockDefinition(id, TexturesIds.Sides(top, bottom, side)));
        ItemRegistry.Register(new ItemDefinition(id, top)
        {
            PlacesBlock = id,
            MaxStack = 64
        });
    }
}