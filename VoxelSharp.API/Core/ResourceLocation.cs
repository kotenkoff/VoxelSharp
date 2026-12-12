using System.Collections.Concurrent;
using VoxelSharp.API.Core;

namespace VoxelSharp.API;

public readonly record struct ResourceLocation(string Namespace, string Path)
{
    private static ConcurrentDictionary<string, ResourceLocation> _locations = new();
    
    /// <summary>Является ли ресурс ванильным?</summary>
    public bool IsVanilla => Namespace == "vanilla";

    public override string ToString() => $"{Namespace}:{Path}";

    public static ResourceLocation Parse(string input, string defaultNamespace)
    {
        if (_locations.TryGetValue(input, out var value) || 
            _locations.TryGetValue(defaultNamespace, out value)) return value;

        if (string.IsNullOrEmpty(input))
            throw new ResourceLocationException("[RESOURCE LOCATION]: Пустой ResourceLocation");
        if (input.Count(c => c == ':') > 1)
            throw new ResourceLocationException($"[RESOURCE LOCATION]: Лишние ':': {input}");

        string newNamespace, newPath;

        if (input.Split(':') is [var ns, var ph, ..])
        {
            newNamespace = ns;
            newPath = ph;
        }
        else
        {
            newNamespace = defaultNamespace;
            newPath = input;
        }

        if (string.IsNullOrEmpty(newNamespace))
            throw new ResourceLocationException($"[RESOURCE LOCATION]: Пустой namespace: '{newNamespace}:{newPath}'");
        if (string.IsNullOrEmpty(newPath))
            throw new ResourceLocationException($"[RESOURCE LOCATION]: Пустой path: '{newNamespace}:{newPath}'");
        foreach (var c in newNamespace)
        {
            var inLower = c is >= 'a' and <= 'z';
            var isDigits = c is >= '0' and <= '9';
            var isUnderscore = c is '_';
            var isDot =  c is '.';

            if (!inLower && !isDigits && !isUnderscore && !isDot)
                throw new ResourceLocationException(
                    $"[RESOURCE LOCATION]: Не допустимый символ в namespace '{newNamespace}': {c}.\n Допустимые символы: [a-z0-9_\\-\\.]");
        }
        foreach (var c in newPath)
        {
            var inLower = c is >= 'a' and <= 'z';
            var isDigits = c is >= '0' and <= '9';
            var isSlash = c is '/';
            var isUnderscore = c is '_';
            var isDot =  c is '.';

            if (!inLower && !isDigits && !isSlash && !isUnderscore && !isDot)
                throw new ResourceLocationException(
                    $"[RESOURCE LOCATION]: Не допустимый символ в path '{newPath}': {c}.\n Допустимые символы: [a-z0-9_\\-\\./]");
        }
        if (newPath[0] == '/' || newPath[^1] == '/')
            throw new ResourceLocationException(
                $"[RESOURCE LOCATION]: path не должен начинаться или заканчиваться символом '/': {newPath}");
        if (newPath.Contains(".."))
            throw new ResourceLocationException($"[RESOURCE LOCATION]: path не должен содержать \"..\": {newPath}");
        
        var loc = new ResourceLocation(newNamespace, newPath);
        _locations.TryAdd($"{newNamespace}:{newPath}", loc);
        return new ResourceLocation(newNamespace, newPath);
    }
    public static ResourceLocation Parse(string input)
    {
        if (_locations.TryGetValue(input, out var value)) return value;
        
        if (string.IsNullOrEmpty(input))
            throw new ResourceLocationException("[RESOURCE LOCATION]: Пустой ResourceLocation");
        if (input.Count(c => c == ':') > 1)
            throw new ResourceLocationException($"[RESOURCE LOCATION]: Лишние ':': {input}");

        string newNamespace, newPath;
        
        if (input.Split(':') is [var ns, var ph, ..])
        {
            newNamespace = ns;
            newPath = ph;
        }
        else
            throw new ResourceLocationException($"[RESOURCE LOCATION]: Отсутствуют ':': {input}");
        if (string.IsNullOrEmpty(newNamespace))
            throw new ResourceLocationException($"[RESOURCE LOCATION]: Пустой namespace");
        if (string.IsNullOrEmpty(newPath))
            throw new ResourceLocationException("[RESOURCE LOCATION]: Пустой path");
        foreach (var c in newNamespace)
        {
            var inLower = c is >= 'a' and <= 'z';
            var isDigits = c is >= '0' and <= '9';
            var isUnderscore = c is '_';
            var isDot =  c is '.';

            if (!inLower && !isDigits && !isUnderscore && !isDot)
                throw new ResourceLocationException(
                    $"[RESOURCE LOCATION]: Не допустимый символ в namespace '{newNamespace}': {c}.\n Допустимые символы: [a-z0-9_\\-\\.]");
        }
        foreach (var c in newPath)
        {
            var inLower = c is >= 'a' and <= 'z';
            var isDigits = c is >= '0' and <= '9';
            var isSlash = c is '/';
            var isUnderscore = c is '_';
            var isDot =  c is '.';

            if (!inLower && !isDigits && !isSlash && !isUnderscore && !isDot)
                throw new ResourceLocationException(
                    $"[RESOURCE LOCATION]: Не допустимый символ в path '{newPath}': {c}.\n Допустимые символы: [a-z0-9_\\-\\./]");
        }
        if (newPath[0] == '/' || newPath[^1] == '/')
            throw new ResourceLocationException(
                $"[RESOURCE LOCATION]: path не должен начинаться или заканчиваться символом '/': {newPath}");
        if (newPath.Contains(".."))
            throw new ResourceLocationException($"[RESOURCE LOCATION]: path не должен содержать \"..\": {newPath}");
        
        
        var loc = new ResourceLocation(newNamespace, newPath);
        _locations.TryAdd($"{newNamespace}:{newPath}", loc);
        return new ResourceLocation(newNamespace, newPath);
    }
}