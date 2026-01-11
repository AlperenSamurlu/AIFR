using System.Collections.Generic;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using Volo.Abp.Application.Services;

namespace AIFR.Food.Interface.IRecipeAppService
{
    public interface IRecipeRecommendationAppService : IApplicationService
    {
        Task<List<RandomRecipeDto>> GetRandomRecipesAsync(RecipeFilterInput input);
    }
}
