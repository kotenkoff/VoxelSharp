using VoxelSharp.API;
using VoxelSharp.API.Core;

namespace VoxelSharp.World;

internal enum BiomeType
{
    Desert,
    Forest,
    Plains,
    Mountains
}

internal readonly struct BiomeParams(
    int baseHeight,
    int amplitude,
    Identifier surface,
    Identifier subsurface)
{
    public readonly int BaseHeight = baseHeight;
    public readonly int Amplitude = amplitude;
    public readonly Identifier Surface = surface;
    public readonly Identifier Subsurface = subsurface;
}