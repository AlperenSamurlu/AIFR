using Volo.Abp.Application.Dtos;

namespace AIFR.Food.DTOs
{
    public class IngredientDto : EntityDto<int>
    {
        public string RecipeId { get; set; }
        public string Text { get; set; }
    }
}
