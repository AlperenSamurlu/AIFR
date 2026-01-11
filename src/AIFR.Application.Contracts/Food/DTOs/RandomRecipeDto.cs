using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace AIFR.Food.DTOs
{
    public class RandomRecipeDto : EntityDto<string>
    {
        public string Title { get; set; }
       
        
        public List<RecipeImageDto> RecipeImages { get; set; }
        public List<IngredientDetailDto> IngredientDetails { get; set; }

        public string PreviewImageUrl { get; set; } 
    }
}
