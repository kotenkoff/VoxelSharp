using System.Numerics;
using System.Runtime.InteropServices;
using Raylib_cs;
using Serilog;
using VoxelSharp.World;

namespace VoxelSharp;

internal static class Program
{
    private static void Main()
    {
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);
     
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console()
            .CreateLogger();
        
        Raylib.SetTraceLogLevel(TraceLogLevel.Warning);
        Raylib.InitWindow(1280, 720, "VoxelSharp");
        Raylib.SetTargetFPS(60);
        Raylib.DisableCursor();
        unsafe
        {
            Raylib.SetTraceLogCallback(&LogCustom);
        }

        //Raylib.ToggleBorderlessWindowed();


        Camera3D camera = new()
        {
            Position = new Vector3(30.0f, 29.0f, 30.0f),
            Target = new Vector3(0.0f, 1.0f, 0.0f),
            FovY = 90.0f,
            Projection = CameraProjection.Perspective
        };
        
        
        VanillaBlocks.RegisterAll();
        
        
        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.SkyBlue);
            Raylib.EndDrawing();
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