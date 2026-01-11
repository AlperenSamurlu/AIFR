using System.Collections.Generic;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using Volo.Abp.Application.Services;

namespace AIFR.Food.Interface
{
    public interface IIngredientDetailAppService : IApplicationService
    {
        Task<List<IngredientDetailDto>> GetByRecipeIdAsync(string recipeId);
        Task<List<string>> GetAllUniqueIngredientsAsync();
        Task<List<string>> SearchIngredientsAsync(string query, int maxResults = 20);
    }
}
