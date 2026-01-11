using Volo.Abp.Application.Dtos;

namespace AIFR.Food.DTOs
{
    public class SuggestMeDto : EntityDto<string>
    {
        public string Title { get; set; }
        public string PreviewImageUrl { get; set; }
    }
}