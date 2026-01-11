using System;
using Volo.Abp.Domain.Entities;

namespace AIFR.Food
{
    public class UserFavoriteRecipe : Entity<int>
    {
        public Guid UserId { get; set; } // ABP Identity
        public string RecipeId { get; set; }
        public DateTime CreatedTime { get; set; } = DateTime.Now;

        public Recipe Recipe { get; set; }
    }
}
