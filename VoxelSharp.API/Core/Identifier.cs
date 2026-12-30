using System.Collections.Concurrent;

namespace VoxelSharp.API.Core;

public readonly record struct Identifier(string Namespace, string Path)
{
    private static readonly ConcurrentDictionary<string, Identifier> Identifiers = new();
    
    /// <summary>Является ли идентификатор ванильным?</summary>
    public bool IsVanilla => Namespace == "vanilla";

    public override string ToString() => $"{Namespace}:{Path}";

    public static Identifier Parse(string input, string defaultNamespace)
    {
        string cacheKey = input.Contains(':') ? input : $"{defaultNamespace}:{input}";
        if (Identifiers.TryGetValue(cacheKey, out var value)) return value;

        if (string.IsNullOrEmpty(input))
            throw new IdentifierException("[RESOURCE LOCATION]: Пустой ResourceLocation");
        if (input.Count(c => c == ':') > 1)
            throw new IdentifierException($"[RESOURCE LOCATION]: Лишние ':': {input}");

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
            throw new IdentifierException($"[RESOURCE LOCATION]: Пустой namespace: '{newNamespace}:{newPath}'");
        if (string.IsNullOrEmpty(newPath))
            throw new IdentifierException($"[RESOURCE LOCATION]: Пустой path: '{newNamespace}:{newPath}'");
        foreach (var c in newNamespace)
        {
            var inLower = c is >= 'a' and <= 'z';
            var isDigits = c is >= '0' and <= '9';
            var isUnderscore = c is '_';
            var isDot =  c is '.';

            if (!inLower && !isDigits && !isUnderscore && !isDot)
                throw new IdentifierException(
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
                throw new IdentifierException(
                    $"[RESOURCE LOCATION]: Не допустимый символ в path '{newPath}': {c}.\n Допустимые символы: [a-z0-9_\\-\\./]");
        }
        if (newPath[0] == '/' || newPath[^1] == '/')
            throw new IdentifierException(
                $"[RESOURCE LOCATION]: path не должен начинаться или заканчиваться символом '/': {newPath}");
        if (newPath.Contains(".."))
            throw new IdentifierException($"[RESOURCE LOCATION]: path не должен содержать \"..\": {newPath}");
        
        var loc = new Identifier(newNamespace, newPath);
        Identifiers.TryAdd($"{newNamespace}:{newPath}", loc);
        return new Identifier(newNamespace, newPath);
    }
    public static Identifier Parse(string input)
    {
        if (Identifiers.TryGetValue(input, out var value)) return value;
        
        if (string.IsNullOrEmpty(input))
            throw new IdentifierException("[RESOURCE LOCATION]: Пустой ResourceLocation");
        if (input.Count(c => c == ':') > 1)
            throw new IdentifierException($"[RESOURCE LOCATION]: Лишние ':': {input}");

        string newNamespace, newPath;
        
        if (input.Split(':') is [var ns, var ph, ..])
        {
            newNamespace = ns;
            newPath = ph;
        }
        else
            throw new IdentifierException($"[RESOURCE LOCATION]: Отсутствуют ':': {input}");
        if (string.IsNullOrEmpty(newNamespace))
            throw new IdentifierException($"[RESOURCE LOCATION]: Пустой namespace");
        if (string.IsNullOrEmpty(newPath))
            throw new IdentifierException("[RESOURCE LOCATION]: Пустой path");
        foreach (var c in newNamespace)
        {
            var inLower = c is >= 'a' and <= 'z';
            var isDigits = c is >= '0' and <= '9';
            var isUnderscore = c is '_';
            var isDot =  c is '.';

            if (!inLower && !isDigits && !isUnderscore && !isDot)
                throw new IdentifierException(
                    $"[RESOURCE LOCATION]: Не допустимый символ в namespace '{newNamespace}': '{c}'.\n Допустимые символы: [a-z0-9_\\-\\.]");
        }
        foreach (var c in newPath)
        {
            var inLower = c is >= 'a' and <= 'z';
            var isDigits = c is >= '0' and <= '9';
            var isSlash = c is '/';
            var isUnderscore = c is '_';
            var isDot =  c is '.';

            if (!inLower && !isDigits && !isSlash && !isUnderscore && !isDot)
                throw new IdentifierException(
                    $"[RESOURCE LOCATION]: Не допустимый символ в path '{newPath}': {c}.\n Допустимые символы: [a-z0-9_\\-\\./]");
        }
        if (newPath[0] == '/' || newPath[^1] == '/')
            throw new IdentifierException(
                $"[RESOURCE LOCATION]: path не должен начинаться или заканчиваться символом '/': {newPath}");
        if (newPath.Contains(".."))
            throw new IdentifierException($"[RESOURCE LOCATION]: path не должен содержать \"..\": {newPath}");
        
        
        var loc = new Identifier(newNamespace, newPath);
        Identifiers.TryAdd($"{newNamespace}:{newPath}", loc);
        return new Identifier(newNamespace, newPath);
    }
}