namespace VoxelSharp.API.Core;

public interface IMod
{
    void OnLoad(IModContext context);
}

public interface IModReady
{
    void OnReady(IModContext context);
}