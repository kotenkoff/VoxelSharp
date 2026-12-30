namespace VoxelSharp.API.UI;

public static class HudRegistry
{
    private static readonly List<IHud> Huds = [];
    
    public static void Register(IHud hud) => Huds.Add(hud);
    public static IReadOnlyList<IHud> GetAll() => Huds;
}