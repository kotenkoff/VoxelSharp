using System.Runtime.InteropServices;
using Raylib_cs;
using Serilog;
using VoxelSharp.API;
using VoxelSharp.API.Core;
using VoxelSharp.API.Data;
using VoxelSharp.API.Logging;
using VoxelSharp.Assets;
using VoxelSharp.Core;
using VoxelSharp.Graphics;
using VoxelSharp.Modding;
using VoxelSharp.World;
using VoxelSharp.World.VanillaWorld;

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
        ApiLog.SetSinks(
            warn => Log.Warning("[API]: {Message}", warn),
            error => Log.Error("[API]: {Message}", error));
        
        Raylib.SetTraceLogLevel(TraceLogLevel.Warning);
        Raylib.SetConfigFlags(ConfigFlags.VSyncHint);
        Raylib.InitWindow(1280, 720, "VoxelSharp");
        Raylib.SetTargetFPS(60);
        Raylib.DisableCursor();
        unsafe
        {
            Raylib.SetTraceLogCallback(&LogCustom);
        }
        
        Raylib.SetExitKey(KeyboardKey.Null);
        
        //Raylib.ToggleBorderlessWindowed();
        
        try
        {
            var textureList = new List<(Identifier id, string path)>();

            ResourceScanner.ScanForTextures("Resources/assets", textureList, "vanilla");
            
            
            ModLoader.LoadAll(textureList);
            
            
            
            
            
            
            
            
            TextureAtlas.Load(textureList);
            
            
            
            
            
            
            
            
            
            
            
            VanillaGame.RegisterAll();
            _game.Run();
            SaveSystem.SaveAll(_game.World);
        }
        catch (Exception e)
        {
            Log.Fatal(e, "Ошибка во время работы:");
        }
        
        TextureAtlas.Unload();
        Raylib.CloseWindow();
    }
    
    [UnmanagedCallersOnly(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvCdecl)])]
    private static unsafe void LogCustom(int logLevel, sbyte* text, sbyte* args)
    {
        string message = Logging.GetLogMessage(new IntPtr(text), new IntPtr(args));
        Console.WriteLine($"[RAYLIB]: {message}");
    }
}