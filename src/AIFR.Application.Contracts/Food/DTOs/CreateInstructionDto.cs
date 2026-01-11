using System.ComponentModel.DataAnnotations;

namespace AIFR.Food.DTOs
{
    public class CreateInstructionDto
    {
        public int StepOrder { get; set; }

        [Required]
        public string Text { get; set; }
    }
}
