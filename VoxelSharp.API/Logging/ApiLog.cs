namespace VoxelSharp.API.Logging;

internal class ApiLog
{
    private static Action<string>? _warningSink;
    private static Action<string>? _errorSink;
    
    internal static void Warning(string message) => _warningSink?.Invoke(message);
    internal static void Error(string message) => _errorSink?.Invoke(message);

    internal static void SetSinks(Action<string> warn, Action<string> error)
    {
        _warningSink = warn;
        _errorSink = error;
    }
}