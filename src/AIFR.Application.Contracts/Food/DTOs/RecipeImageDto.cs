using Volo.Abp.Application.Dtos;

namespace AIFR.Food.DTOs
{
    public class RecipeImageDto : EntityDto<int>
    {
        public string RecipeId { get; set; }
        public string ImageId { get; set; }
        public string ImageUrl { get; set; }
    }
}
