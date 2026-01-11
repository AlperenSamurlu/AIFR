using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities;

namespace AIFR.Food
{
    public class Recipe : Entity<string>
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public string Partition { get; set; }
        public DateTime CreatedTime { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Ingredient> Ingredients { get; set; }
        public virtual ICollection<Instruction> Instructions { get; set; }
        public virtual ICollection<RecipeImage> RecipeImages { get; set; }
        public virtual ICollection<IngredientDetail> IngredientDetails { get; set; }
        public virtual ICollection<UserFavoriteRecipe> UserFavorites { get; set; }
        public virtual RecipeVector RecipeVector { get; set; }

        public Recipe(string id)
        {
            Id = id;
        }
    private Recipe() { }
    }
}
