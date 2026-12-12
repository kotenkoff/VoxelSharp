using System.Numerics;
using System.Runtime.InteropServices;
using Raylib_cs;
using Serilog;
using VoxelSharp.API;
using VoxelSharp.API.Blocks;
using VoxelSharp.Core;
using VoxelSharp.World;

namespace VoxelSharp;

internal static class Program
{
    private static Game _game = new();
    
    private static void Main()
    {
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);
     
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();
        
        Raylib.SetTraceLogLevel(TraceLogLevel.Warning);
        Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint);
        Raylib.InitWindow(1280, 720, "VoxelSharp");
        Raylib.SetTargetFPS(60);
        Raylib.DisableCursor();
        unsafe
        {
            Raylib.SetTraceLogCallback(&LogCustom);
        }
        
        VanillaBlocks.RegisterAll();


        try
        {
            _game.Run();
        }
        catch (Exception e)
        {
            Log.Error(e, "Ошибка во время работы");
        }
        
        
        Raylib.CloseWindow();
    }
    
    [UnmanagedCallersOnly(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvCdecl)])]
    private static unsafe void LogCustom(int logLevel, sbyte* text, sbyte* args)
    {
        string message = Logging.GetLogMessage(new IntPtr(text), new IntPtr(args));
        Console.WriteLine($"[RAYLIB]: {message}");
    }
}