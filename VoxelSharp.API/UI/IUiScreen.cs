namespace VoxelSharp.API.UI;

public interface IUiScreen
{
    void Update(IUiContext ctx, float dt);
    void Draw(IUiContext ctx);
}