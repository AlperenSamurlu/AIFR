using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AIFR.Food.DTOs
{
    public class CreateUpdateRecipeDto
    {
        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        [MaxLength(1000)]
        public string Url { get; set; }

        [MaxLength(20)]
        public string Partition { get; set; }

        public List<CreateIngredientDto> Ingredients { get; set; }
        public List<CreateInstructionDto> Instructions { get; set; }
    }
}
