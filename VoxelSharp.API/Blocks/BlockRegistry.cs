using System.Diagnostics.CodeAnalysis;

namespace VoxelSharp.API.Blocks;

public static class BlockRegistry
{
    private static Dictionary<ushort, BlockDefinition> _byId = new();
    private static Dictionary<ResourceLocation, ushort> _byLoc = new();

    private static ushort _next = 1;

    private static readonly BlockDefinition Fallback = new(
        Vanilla.BlockAir,
        TexturesIds.Uniform(ResourceLocation.Parse("vanilla:textures/missing.png")));
    
    /// <summary>Регистрирует блок.</summary>
    /// <param name="blockDef">Определение блока.</param>
    /// <exception cref="BlockRegistryException">Выбрасывается если указанный блок уже зарегистрирован.</exception>
    public static void Register(BlockDefinition blockDef)
    {
        if (!_byLoc.ContainsKey(blockDef.Name))
            throw new BlockRegistryException($"Блок '{blockDef.Name}' уже зарегистрирован");
        _byLoc[blockDef.Name] = _next;
        _byId[_next++] = blockDef;
    }
    
    /// <summary>Регистрирует простой блок (с дефолтными параметрами и одинаковой текстурой на всех сторонах).</summary>
    /// <param name="name">Имя нового блока.</param>
    /// <param name="allTexture">Текстура для всех сторон блока.</param>
    public static void RegisterSimple(ResourceLocation name, ResourceLocation allTexture) =>
        Register(new BlockDefinition(name, TexturesIds.Uniform(allTexture)));

    /// <summary>Возвращает определение блока по его имени.</summary>
    /// <param name="loc">Имя блока.</param>
    /// <param name="blockDef">Итоговое определение.</param>
    /// <returns>true - если blockDef не null, false - если blockDef null.</returns>
    public static bool TryGetBlockDefinition(ResourceLocation loc, out BlockDefinition? blockDef)
    {
        var result = _byLoc.TryGetValue(loc, out var id);

        if (result) _byId.TryGetValue(id, out blockDef);
        else blockDef = null;
        
        return result;
    }

    /// <summary>Возвращает id блока по его имени.</summary>
    /// <param name="loc">Имя блока.</param>
    /// <param name="id">Итоговый id.</param>
    /// <returns>true - если блок под таким id существует, false - если такого нет.</returns>
    public static bool TryGetId(ResourceLocation loc, out ushort id)
    {
        return _byLoc.TryGetValue(loc, out id);
    }
}