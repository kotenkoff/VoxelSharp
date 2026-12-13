namespace VoxelSharp.API.Core;

public readonly record struct Version(int  Major, int Minor, int Patch)
{
    public override string ToString() => $"{Major}.{Minor}.{Patch}";

    /// <summary>Парсит строку в <see cref="Version"/>.</summary>
    /// <param name="s">Строка, из которой надо получить <see cref="Version"/>.</param>
    /// <returns><see cref="Version"/> из строки.</returns>
    /// <exception cref="FormatException">Если входная строка представляет собой не правильный <see cref="Version"/>.</exception>
    public static Version Parse(string s)
    {
        if (!TryParse(s, out var v))
            throw new FormatException($"Невалидная версия: '{s}'");
        return v;
    }
    
    public static bool TryParse(string s, out Version result)
    {
        result = default;
        
        if (string.IsNullOrEmpty(s)) return false;
        
        var parts = s.Split('.');
        if (parts.Length != 3) return false;

        if (!int.TryParse(parts[0], out var major)) return false;
        if (major < 0) return false;
        if (!int.TryParse(parts[1], out var minor)) return false;
        if (minor < 0) return false;
        if (!int.TryParse(parts[2], out var patch)) return false;
        if (patch < 0) return false;
        
        result = new Version(major, minor, patch);
        
        return true;
    }
    
    public int CompareTo(Version other)
    {
        int c = Major.CompareTo(other.Major);
        if (c != 0) return c;
        c = Minor.CompareTo(other.Minor);
        if (c != 0) return c;
        return Patch.CompareTo(other.Patch);
    }
    
    public static bool operator <(Version a, Version b) => a.CompareTo(b) < 0;
    public static bool operator >(Version a, Version b) => a.CompareTo(b) > 0;
    public static bool operator <=(Version a, Version b) => a.CompareTo(b) <= 0;
    public static bool operator >=(Version a, Version b) => a.CompareTo(b) >= 0;
}