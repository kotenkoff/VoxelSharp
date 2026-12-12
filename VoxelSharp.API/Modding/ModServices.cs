using System.Collections.Concurrent;
using VoxelSharp.API.Core;

namespace VoxelSharp.API.Modding;

public static class ModServices
{
    private static ConcurrentDictionary<Type, object> _services = new();

    /// <summary></summary>
    /// <param name="service"></param>
    /// <typeparam name="T"></typeparam>
    /// <exception cref="ModServicesException"></exception>
    public static void Register<T>(T service) where T : class
    {
        if (_services.ContainsKey(service.GetType()))
            throw new ModServicesException($"Указанный сервис уже зарегистрирован: {service}");
        _services[service.GetType()] = service;
    }

    public static bool TryGet<T>(out T? service) where T : class
    {
        _services.TryGetValue(typeof(T), out var result);
        service = (T)result;
        return service != null;
    }

    public static void Unregister<T>(T service) where T : class
    {
        if (!_services.TryRemove(service.GetType(), out _))
            throw new ModServicesException($"Указанный сервис не был зарегистрирован: {service}");
    }
}