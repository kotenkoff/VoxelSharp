using VoxelSharp.API.Core;

namespace VoxelSharp.API.Blocks;

/// <summary>Глобальный регистр блоков.</summary>
public static class BlockRegistry
{
    private static Dictionary<ushort, BlockDefinition> _byId = new();
    private static Dictionary<Identifier, ushort> _byLoc = new();

    private static ushort _next = 1;

    public const ushort BlockAirId = 0;
    
    /// <summary>Регистрирует блок.</summary>
    /// <param name="blockDef">Определение блока.</param>
    /// <exception cref="BlockRegistryException">Если указанный блок уже зарегистрирован.</exception>
    public static void Register(BlockDefinition blockDef)
    {
        if (!_byLoc.TryAdd(blockDef.Name, _next))
            throw new BlockRegistryException($"Блок '{blockDef.Name}' уже зарегистрирован");
        _byId[_next++] = blockDef;
    }
    
    /// <summary>Регистрирует простой блок (с дефолтными параметрами и одинаковой текстурой на всех сторонах).</summary>
    /// <param name="name">Имя нового блока.</param>
    /// <param name="allTexture">Текстура для всех сторон блока.</param>
    public static void RegisterSimple(Identifier name, Identifier allTexture) =>
        Register(new BlockDefinition(name, TexturesIds.Uniform(allTexture)));

    /// <summary>Возвращает <see cref="BlockDefinition"/> блока по его имени.</summary>
    /// <param name="rl">Имя блока.</param>
    /// <returns><see cref="BlockDefinition"/> блока.</returns>
    /// <exception cref="BlockRegistryException">Если указанного блока нет в регистре.</exception>
    public static BlockDefinition GetDefinition(Identifier rl)
    {
        if (!_byLoc.TryGetValue(rl, out var id))
            throw new BlockRegistryException($"Блок '{rl.ToString()}' отсутствует в регистре");
        return _byId[id];
    }

    internal static BlockDefinition GetDefinition(ushort id)
    {
        if (!_byId.TryGetValue(id, out var result))
            throw new BlockRegistryException($"Блок под таким id не зарегистрирован в регистре: '{id}'");
        return result;
    }
    
    /// <summary>Возвращает <see cref="BlockDefinition"/> блока по его имени.</summary>
    /// <param name="loc">Имя блока.</param>
    /// <param name="blockDef">Итоговое определение.</param>
    /// <returns><c>true</c> - если blockDef не <c>null</c>, <c>false</c> - если blockDef <c>null</c>.</returns>
    public static bool TryGetBlockDefinition(Identifier loc, out BlockDefinition? blockDef)
    {
        var result = _byLoc.TryGetValue(loc, out var id);

        if (result) _byId.TryGetValue(id, out blockDef);
        else blockDef = null;
        
        return result;
    }
    
    internal static bool TryGetBlockDefinition(ushort id, out BlockDefinition? blockDef)
    {
        bool result = _byId.TryGetValue(id, out var def);
        
        if (result) blockDef = def;
        else blockDef = null;
        
        return result;
    }

    /// <summary>Возвращает id блока по его имени.</summary>
    /// <param name="loc">Имя блока.</param>
    /// <param name="id">Итоговый id.</param>
    /// <returns><c>true</c> - если блок под таким id существует, <c>false</c> - если такого нет.</returns>
    public static bool TryGetId(Identifier loc, out ushort id)
    {
        return _byLoc.TryGetValue(loc, out id);
    }

    /// <summary>Зарегистрирован ли указанный блок?</summary>
    /// <param name="loc">Имя блока.</param>
    /// <returns><c>true</c> - если блок зарегистрирован, <c>false</c> - если нет.</returns>
    public static bool IsRegistered(Identifier loc) => _byLoc.ContainsKey(loc);

    public static IEnumerable<BlockDefinition> GetAll() => _byId.Values;
    
    
    
    internal static bool IsZeroRegistered() => _byId.Count == 0;
}