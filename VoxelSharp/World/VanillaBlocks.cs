using Serilog;

namespace VoxelSharp.World;

public static class VanillaBlocks
{
    public static void RegisterAll()
    {
        try
        {

        }
        catch (Exception e)
        {
            Log.Fatal(e, "Ошибка регистрации ванильных блоков");
            throw;
        }
    }
}