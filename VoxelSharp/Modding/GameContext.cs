using VoxelSharp.API.Core;
using Version = VoxelSharp.API.Core.Version;

namespace VoxelSharp.Modding;

internal class GameContext(IModLogger modLogger, string modId, string modName, Version version) : IModContext
{
    public IModLogger Logger { get; } = modLogger;
    public string ModId { get; } = modId;
    public string ModName { get; } = modName;
    public Version ModVersion { get; } = version;
}