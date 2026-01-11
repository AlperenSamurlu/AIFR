using Volo.Abp.Application.Dtos;

namespace AIFR.Food.DTOs
{
    public class InstructionDto : EntityDto<int>
    {
        public string RecipeId { get; set; }
        public int StepOrder { get; set; }
        public string Text { get; set; }
    }
}
