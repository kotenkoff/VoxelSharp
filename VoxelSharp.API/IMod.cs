namespace VoxelSharp.API;

public interface IMod
{
    void OnLoad(IModContext context);
}

public interface IModReady
{
    void OnReady(IModContext context);
}