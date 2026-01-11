using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace AIFR.Food.DTOs
{
    public class RecipeDto : EntityDto<string>
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public string Partition { get; set; }
        public DateTime CreatedTime { get; set; }

        public List<IngredientDto> Ingredients { get; set; }
        public List<InstructionDto> Instructions { get; set; }
        public List<RecipeImageDto> RecipeImages { get; set; }
        public List<IngredientDetailDto> IngredientDetails { get; set; }
    }
}
