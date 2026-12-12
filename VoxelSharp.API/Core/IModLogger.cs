namespace VoxelSharp.API.Core;

public interface IModLogger
{
    void Info(string message);
    void Warning(string message);
    void Error(string message);
    void Error(string message, Exception exception);
}