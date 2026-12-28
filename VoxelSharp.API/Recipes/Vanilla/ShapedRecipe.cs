using VoxelSharp.API.Core;
using VoxelSharp.API.Items;

namespace VoxelSharp.API.Recipes.Vanilla;

public class ShapedRecipe : IRecipe
{
    private readonly ItemStack _result;
    private readonly string[] _pattern;              // ["RRR", " S ", " S "]
    private readonly Dictionary<char, Identifier> _key;
    
    public ShapedRecipe(ItemStack result, string[] pattern, Dictionary<char, Identifier> key)
    {
        _result = result;
        _pattern = pattern;
        _key = key;
    }
    
    public RecipeMatch? TryCraft(CraftingGrid grid)
    {
        int patternH = _pattern.Length;
        int patternW = _pattern[0].Length;
        
        // Сдвиг паттерна внутри сетки (для 2x2 в 3x3 — 4 сдвига)
        for (int shiftY = 0; shiftY <= grid.Height - patternH; shiftY++)
        for (int shiftX = 0; shiftX <= grid.Width - patternW; shiftX++)
        {
            if (MatchesAt(grid, shiftX, shiftY)) 
            {
                var consumed = new List<int>();
                for (int py = 0; py < patternH; py++)
                for (int px = 0; px < patternW; px++)
                {
                    if (_pattern[py][px] != ' ')
                        consumed.Add((shiftY + py) * grid.Width + (shiftX + px));
                }
                return new RecipeMatch(_result, consumed.ToArray());
            }
        }
        return null;
    }
    
    private bool MatchesAt(CraftingGrid grid, int shiftX, int shiftY)
    {
        int patternH = _pattern.Length;
        int patternW = _pattern[0].Length;
        
        for (int y = 0; y < grid.Height; y++)
        for (int x = 0; x < grid.Width; x++)
        {
            var stack = grid[x, y];
            
            // Внутри паттерна?
            bool inPattern = x >= shiftX && x < shiftX + patternW 
                                         && y >= shiftY && y < shiftY + patternH;
            
            if (!inPattern)
            {
                if (stack is not null) return false;   // вне паттерна должно быть пусто
                continue;
            }
            
            char c = _pattern[y - shiftY][x - shiftX];
            if (c == ' ')
            {
                if (stack is not null) return false;   // пробел = пусто
            }
            else
            {
                if (stack is null) return false;
                if (!_key.TryGetValue(c, out var required)) return false;
                if (stack.Value.ItemId != required) return false;
            }
        }
        return true;
    }
}