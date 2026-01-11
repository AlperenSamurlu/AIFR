using System.Threading.Tasks;
using AIFR.Food.DTOs;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace AIFR.Food.Interface.IRecipeAppService
{
    public interface IRecipeCrudAppService : IApplicationService
    {
        Task<RecipeDto> GetAsync(string id);
        Task<PagedResultDto<RecipeDto>> GetPagedListAsync(PagedAndSortedResultRequestDto input);
        Task<RecipeDto> CreateAsync(CreateUpdateRecipeDto input);
        Task<RecipeDto> UpdateAsync(string id, CreateUpdateRecipeDto input);
        Task DeleteAsync(string id);
    }
}
