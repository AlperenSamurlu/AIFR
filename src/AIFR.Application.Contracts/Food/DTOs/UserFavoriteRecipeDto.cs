using System;
using Volo.Abp.Application.Dtos;

namespace AIFR.Food.DTOs
{
    public class UserFavoriteRecipeDto : EntityDto<int>
    {
        public Guid UserId { get; set; }
        public string RecipeId { get; set; }
        public DateTime CreatedTime { get; set; }
    }
}
