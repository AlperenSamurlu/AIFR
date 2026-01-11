using System.ComponentModel.DataAnnotations;


namespace AIFR.Food.DTOs
{
    public class CreateIngredientDto
    {
        [Required]
        public string Text { get; set; }
    }
}
