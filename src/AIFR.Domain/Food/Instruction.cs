using Volo.Abp.Domain.Entities;

namespace AIFR.Food
{
    public class Instruction : Entity<int>
    {
        public string RecipeId { get; set; }
        public int StepOrder { get; set; }
        public string Text { get; set; }

        public Recipe Recipe { get; set; }
    }
}
