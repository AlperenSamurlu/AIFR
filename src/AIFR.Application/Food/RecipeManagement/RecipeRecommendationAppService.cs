using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using AIFR.Food.Interface.IRecipeAppService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace AIFR.Food.RecipeManagement
{
    [RemoteService(Name = "Default")]
    [Route("api/app/recipe-recommendation")]
    public class RecipeRecommendationAppService : RecipeBaseService, IRecipeRecommendationAppService
    {
        public RecipeRecommendationAppService(
            IRepository<Recipe, string> recipeRepository,
            IRepository<RecipeImage, int> recipeImageRepository,
            IRepository<IngredientDetail, int> ingredientDetailRepository)
            : base(recipeRepository, recipeImageRepository, ingredientDetailRepository)
        {
        }

        [HttpPost]
        [Route("random")]
        [Authorize]
        public async Task<List<RandomRecipeDto>> GetRandomRecipesAsync(RecipeFilterInput input)
        {
            var validIngredients = input?.SelectedIngredients?
                .Where(i => !string.IsNullOrWhiteSpace(i))
                .ToList();

            var randomIds = await GetRandomRecipeIdsAsync(6, validIngredients?.Any() == true ? validIngredients : null);
            var recipes = await GetMultipleRecipesAsync(randomIds, r => r.RecipeImages, r => r.IngredientDetails);

            return ObjectMapper.Map<List<Recipe>, List<RandomRecipeDto>>(recipes);
        }
    }
}