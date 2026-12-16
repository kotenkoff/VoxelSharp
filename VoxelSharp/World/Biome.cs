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
    ResourceLocation surface,
    ResourceLocation subsurface)
{
    public readonly int BaseHeight = baseHeight;
    public readonly int Amplitude = amplitude;
    public readonly ResourceLocation Surface = surface;
    public readonly ResourceLocation Subsurface = subsurface;
}