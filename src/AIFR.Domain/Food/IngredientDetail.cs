using Volo.Abp.Domain.Entities;

namespace AIFR.Food
{
    public class IngredientDetail : Entity<int>
    {
        public string RecipeId { get; set; }
        public string Text { get; set; }
        public bool IsValid { get; set; }

        public Recipe Recipe { get; set; }
    }
}
