using VoxelSharp.API.Core;

namespace VoxelSharp.API.Items;

public static class ItemRegistry
{
    private static Dictionary<ushort, ItemDefinition> _definitions = new();
    private static Dictionary<Identifier, ushort> _identifiers = new() ;

    private static ushort _next;

    public static void Register(ItemDefinition definition)
    {
        if (!_definitions.TryAdd(_next, definition))
            throw new ItemRegistryException($"Item {definition.Name} has already been registered");
        _identifiers[definition.Name] = _next++;
    }

    public static ItemDefinition GetDefinition(Identifier id)
    {
        if (!TryGetDefinition(id, out var def))
            throw new ItemRegistryException($"Item '{id}' not registered");
        return def;
    }

    internal static ItemDefinition GetDefinition(ushort id)
    {
        if (!_definitions.TryGetValue(id, out var def))
            throw new ItemRegistryException($"Item '{id}' not registered");
        return def;
    }


    public static bool TryGetDefinition(Identifier identifier, out ItemDefinition definition)
    {
        var result = _identifiers.TryGetValue(identifier, out var id);

        if (result) _definitions.TryGetValue(id, out definition!);
        else definition = null!;
        
        return result;
    }
    
    internal static bool TryGetId(Identifier identifier, out ushort id) => _identifiers.TryGetValue(identifier, out id);
    
    
    public static bool IsRegistered(Identifier id) => _identifiers.ContainsKey(id);
    
    
    public static IEnumerable<ItemDefinition> GetAll() => _definitions.Values;
    
    
    
    public static void RegisterSimple(Identifier name, Identifier texture, int stack = 64) =>
        Register(new ItemDefinition(name, texture) { MaxStack = stack });
    public static void RegisterSimple(string name, string texture, int stack = 64) =>
        Register(new ItemDefinition(Identifier.Parse(name), Identifier.Parse(texture)) { MaxStack = stack });
    public static void RegisterSingle(Identifier name, Identifier texture) =>
        Register(new ItemDefinition(name, texture) { MaxStack = 1 });
}