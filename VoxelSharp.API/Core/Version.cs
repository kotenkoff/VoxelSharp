namespace VoxelSharp.API.Core;

public readonly record struct Version(int  Major, int Minor, int Patch)
{
    public override string ToString() => $"{Major}.{Minor}.{Patch}";

    public static bool operator <(Version a, Version b) => a.Major < b.Major || a.Minor < b.Minor || a.Patch < b.Patch;
    public static bool operator >(Version a, Version b) => a.Major > b.Major || a.Minor > b.Minor || a.Patch > b.Patch;
}