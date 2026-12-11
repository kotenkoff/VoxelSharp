using Raylib_cs;

internal static class Program
{
    private static void Main()
    {
        Raylib.SetTraceLogLevel(TraceLogLevel.Warning);
        Raylib.InitWindow(1280, 720, "VoxelSharp");

        Raylib.ToggleBorderlessWindowed();

        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.SkyBlue);
            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}
