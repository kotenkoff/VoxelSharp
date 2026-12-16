using Serilog;
using VoxelSharp.API.Core;

namespace VoxelSharp.Modding;

internal class GameLogger(string prefix) : IModLogger
{
    public void Info(string message)
    {
        Log.Information("[{Prefix}]: {Message}", prefix, message);
    }

    public void Warning(string message)
    {
        Log.Warning("[{Prefix}]: {Message}", prefix, message);
    }

    public void Error(string message)
    {
        Log.Error("[{Prefix}]: {Message}", prefix, message);
    }

    public void Error(string message, Exception exception)
    {
        Log.Error(exception, "[{Prefix}]: {Message}", prefix, message);
    }
}