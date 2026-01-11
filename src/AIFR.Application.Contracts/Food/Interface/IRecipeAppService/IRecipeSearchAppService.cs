using System.Collections.Generic;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using Volo.Abp.Application.Services;

namespace AIFR.Food.Interface.IRecipeAppService
{
    public interface IRecipeSearchAppService : IApplicationService
    {
        Task<List<RecipeSearchDto>> SearchAsync(RecipeSearchInput input);
        Task<RecipeDto> GetSearchResultDetailAsync(string id);
    }
}
