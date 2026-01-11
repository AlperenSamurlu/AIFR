using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using AIFR.Food.Interface.IRecipeAppService;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;

namespace AIFR.Food.RecipeManagement
{
    [RemoteService(Name = "Default")]
    [Route("api/app/recipe-search")]
    public class RecipeSearchAppService : RecipeBaseService, IRecipeSearchAppService
    {
        public RecipeSearchAppService(
            IRepository<Recipe, string> recipeRepository,
            IRepository<RecipeImage, int> recipeImageRepository,
            IRepository<IngredientDetail, int> ingredientDetailRepository)
            : base(recipeRepository, recipeImageRepository, ingredientDetailRepository)
        {

        }

        [HttpPost]
        [Route("search")]
        [Authorize]
        public async Task<List<RecipeSearchDto>> SearchAsync(RecipeSearchInput input)
        {
            var queryText = input.Query?.Trim()?.ToLower();

            var recipeQuery = await _recipeRepository.GetQueryableAsync();

            if (!string.IsNullOrWhiteSpace(queryText))
            {
                recipeQuery = recipeQuery.Where(r => r.Title.ToLower().Contains(queryText));
            }

            if (input.SelectedIngredients != null && input.SelectedIngredients.Any(i => !string.IsNullOrWhiteSpace(i)))
            {
                var filteredRecipeIds = await ApplyIngredientFilterAsync(input.SelectedIngredients);

                if (filteredRecipeIds.Count != 0)
                {
                    recipeQuery = recipeQuery.Where(r => filteredRecipeIds.Contains(r.Id));
                }
                else
                {
                    return [];
                }
            }

            var recipes = await recipeQuery
                .AsNoTracking()
                .Take(20)
                .Select(r => new { r.Id, r.Title })
                .ToListAsync();

            var recipeIds = recipes.Select(r => r.Id).ToList();
            var imageQuery = await _recipeImageRepository.GetQueryableAsync();

            var firstImages = await imageQuery
                .AsNoTracking()
                .Where(img => recipeIds.Contains(img.RecipeId) && !string.IsNullOrWhiteSpace(img.ImageUrl))
                .GroupBy(img => img.RecipeId)
                .Select(g => new
                {
                    RecipeId = g.Key,
                    g.OrderBy(x => x.Id).First().ImageUrl
                })
                .ToListAsync();

            var result = recipes.Select(recipe => new RecipeSearchDto
            {
                Id = recipe.Id,
                Title = recipe.Title,
                ImageUrl = firstImages.FirstOrDefault(img => img.RecipeId == recipe.Id)?.ImageUrl ?? ""
            }).ToList();

            return result;
        }

        [HttpGet]
        [Route("{id}/search-result-detail")]
        [Authorize]
        public async Task<RecipeDto> GetSearchResultDetailAsync(string id)
        {
            return await GetRecipeDtoAsync(id);
        }
    }
}