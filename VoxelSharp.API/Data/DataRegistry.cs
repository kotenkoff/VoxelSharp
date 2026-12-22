using VoxelSharp.API.Blocks;
using VoxelSharp.API.Core;

namespace VoxelSharp.API.Data;

public static class DataRegistry
{
    private static Dictionary<Identifier, Func<IBlockData>> _datas = new();
    
    public static void Register(Identifier dataId, Func<IBlockData> factory)
    {
        if (!_datas.TryAdd(dataId, factory))
            throw new DataRegistryException($"Data {dataId} already registered");
    }

    public static bool TryCreate(Identifier dataId, out IBlockData data)
    {
        data = null!;
        if (!_datas.TryGetValue(dataId, out var func)) return false;
        data = func();
        return true;
    }
}