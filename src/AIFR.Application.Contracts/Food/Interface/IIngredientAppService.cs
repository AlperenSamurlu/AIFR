using System.Collections.Generic;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using Volo.Abp.Application.Services;

namespace AIFR.Food.Interface
{
    public interface IIngredientAppService : IApplicationService
    {
        Task<List<IngredientDto>> GetByRecipeIdAsync(string recipeId);
    }
}
