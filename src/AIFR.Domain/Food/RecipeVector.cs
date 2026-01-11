using System;
using Volo.Abp.Domain.Entities;
using Pgvector;

namespace AIFR.Food
{
    public class RecipeVector : Entity<string>
    {
        public Vector ContentVector { get; set; } 

        public string VectorModel { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual Recipe Recipe { get; set; }

        public RecipeVector(string recipeId)
        {
            Id = recipeId;
        }

        private RecipeVector() { }
    }
}