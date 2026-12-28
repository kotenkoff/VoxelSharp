using System.Numerics;
using Raylib_cs;
using VoxelSharp.API.Items;
using VoxelSharp.Graphics;

namespace VoxelSharp.Helpers;

public static class UiHelpers
{
    public static void DrawSlot(ItemStack? stack, int x, int y, bool hovered, int slotSize)
    {
        Raylib.DrawRectangle(x, y, slotSize, slotSize, new Color(40, 40, 40, 255));

        if (stack is not null && ItemRegistry.TryGetDefinition(stack.Value.ItemId, out var def))
        {
            var srcRect = TextureAtlas.GetPixelRectangle(def.Texture);
            var dstRect = new Rectangle(x + 4, y + 4, slotSize - 8, slotSize - 8);
            Raylib.DrawTexturePro(TextureAtlas.Texture, srcRect, dstRect,
                Vector2.Zero, 0f, Color.White);
            
            if (stack.Value.Count > 1)
                Raylib.DrawText(stack.Value.Count.ToString(),
                    x + slotSize - 20, y + slotSize - 16, 12, Color.White);
        }

        Color border = hovered ? Color.White : new Color(80, 80, 80, 255);
        int borderW = hovered ? 3 : 1;
        Raylib.DrawRectangleLinesEx(new Rectangle(x, y, slotSize, slotSize), borderW, border);
    }
}