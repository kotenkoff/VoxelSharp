namespace VoxelSharp.API.Core;

public interface IModContext
{
    IModLogger Logger { get; }
    
    string ModId { get; }
    string ModName { get; }
    Version ModVersion { get; }
}