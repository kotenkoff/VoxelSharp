using VoxelSharp.API.Core;
using VoxelSharp.API.Items;

namespace VoxelSharp.API.Recipes.Vanilla;

// Только для 4-х угольных рецептов (в форме квадратов или прямоугольников)
public class ShapedRecipe(ItemStack result, string[] pattern, Dictionary<char, Identifier> key) : IRecipe
{
    public ItemStack Result { get; } = result;
    private readonly string[] _pattern = pattern;                   // ["RRR", " S ", " S "]
    private readonly Dictionary<char, Identifier> _key = key;       // 'R' -> ruby, 'S' -> stick
    
    public RecipeMatch? TryCraft(CraftingGrid grid)
    {
        (int x, int y) patternSize = (_pattern[0].Length, _pattern.Length);
        (int x, int y) gridSize = (grid.Width, grid.Height);

        if (patternSize.x > gridSize.x || patternSize.y > gridSize.y
            || patternSize.x * patternSize.y > gridSize.x * gridSize.y) return null;

        for (int i = 0; i < grid.Size; i++)
        {
            // Координаты i в сетке
            int x = i % grid.Width;
            int y = i / grid.Width;

            int up = y - patternSize.y;         // Левый вверх паттерна. Высота относительно y
            if (up < 0) continue;       // Если вверх ниже 0, то мы вне массива
            
            int width = x  + patternSize.x;     // Правый край паттерна. Ширина относительно x
            if (width > gridSize.x) continue;   // Если край за шириной сетки, то мы вне массива
            
            int[] consumedCounts = new int[grid.Size];
            
            int patternSizeVolume =  patternSize.x * patternSize.y;
            int row = 0;
            for (int i2 = y * grid.Width + x, s = 0; i2 < patternSizeVolume; i2++, s++)
            {
                var stack = grid[i2];
                var currentChar = _pattern[row][s];
                
                if (currentChar == ' ')
                {
                    if (stack is not null) return null;
                    goto end;
                }

                if (stack is not null)
                {
                    var gridItem = stack.Value.ItemId;
                    if (_key.TryGetValue(currentChar, out var patternItem))
                    {
                        if (!(patternItem == gridItem)) return null;
                        consumedCounts[i2] = 1;
                    }
                    else return null;
                }
                else return null;
                
                end:
                if (s >= patternSize.x)
                {
                    row++;
                    s = -1;
                }
            }

            return new RecipeMatch()
            {
                Result = Result,
                ConsumedCounts = consumedCounts
            };
        }

        return null;
    }
}