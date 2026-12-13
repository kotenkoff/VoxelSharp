using System.Runtime.InteropServices;
using Raylib_cs;
using Serilog;
using VoxelSharp.API;
using VoxelSharp.Core;
using VoxelSharp.Graphics;
using VoxelSharp.Modding;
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
        //Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint);
        Raylib.InitWindow(1280, 720, "VoxelSharp");
        Raylib.SetTargetFPS(60);
        Raylib.DisableCursor();
        unsafe
        {
            Raylib.SetTraceLogCallback(&LogCustom);
        }
        
        //Raylib.ToggleBorderlessWindowed();
        
        try
        {
            var texturePaths = new List<(ResourceLocation id, string path)>
            {
                (ResourceLocation.Parse("vanilla:textures/block1.png"), "Resources/assets/textures/block1.png"),
                (ResourceLocation.Parse("vanilla:textures/block2.png"), "Resources/assets/textures/block2.png"),
                (ResourceLocation.Parse("vanilla:textures/dirty.png"), "Resources/assets/textures/dirty.png"),
                (ResourceLocation.Parse("vanilla:textures/sand.png"), "Resources/assets/textures/sand.png"),
                (ResourceLocation.Parse("vanilla:textures/snow.png"), "Resources/assets/textures/snow.png"),
                (ResourceLocation.Parse("vanilla:textures/wood.png"), "Resources/assets/textures/wood.png"),
                (ResourceLocation.Parse("vanilla:textures/leaves.png"), "Resources/assets/textures/leaves.png"),
            };

            
            
            
            
            ModLoader.LoadAll();
            
            
            
            
            
            
            
            
            //TextureAtlas.Load(texturePaths);
            
            
            
            
            
            
            
            
            
            
            
            //VanillaGame.RegisterAll();
            //_game.Run();
            //SaveSystem.SaveAll(_game.World);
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