using System.Collections.Generic;

namespace AIFR.Food.DTOs
{
    public class RecipeFilterInput
    {
        public List<string> SelectedIngredients { get; set; } = new List<string>();
    }
}