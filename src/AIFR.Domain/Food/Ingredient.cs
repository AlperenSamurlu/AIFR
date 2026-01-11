using Volo.Abp.Domain.Entities;

namespace AIFR.Food
{
    public class Ingredient : Entity<int>
    {
        public string RecipeId { get; set; }
        public string Text { get; set; }

        public Recipe Recipe { get; set; }
    }
}
