using Volo.Abp.Application.Dtos;

namespace AIFR.Food.DTOs
{
    public class IngredientDetailDto : EntityDto<int>
    {
        public string RecipeId { get; set; }
        public string Text { get; set; }
        public bool IsValid { get; set; }
    }
}
