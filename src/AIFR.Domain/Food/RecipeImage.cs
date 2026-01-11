using System.ComponentModel.DataAnnotations;
using Volo.Abp.Domain.Entities;

namespace AIFR.Food
{
    public class RecipeImage : Entity<int>
    {
        public string RecipeId { get; set; }
        public string ImageId { get; set; }



        [MaxLength(2048)]

        public string ImageUrl { get; set; }

        public Recipe Recipe { get; set; }
        public bool IsChecked { get; set; } = false;

    }
}
