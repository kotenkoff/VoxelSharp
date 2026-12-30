using VoxelSharp.API.Core;
using VoxelSharp.API.UI;

namespace VoxelSharp.Vanilla.UI;

public class HealthHud : IHud
{
    private readonly Identifier _heartTex = Identifier.Parse("vanilla:textures/hud_heart.png");
    
    public void Draw(IUiContext ctx)
    {
        if (ctx.IsScreenOpen) return;
        
        for (int i = 0; i < 10; i++)
            ctx.DrawTexture(_heartTex, new Rect(10 + i * 20, 10, 16, 16));
    }
}