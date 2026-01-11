using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using AIFR.Food.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace AIFR.Food
{
    [Route("api/app/ingredient-detail")]
    public class IngredientDetailAppService : ApplicationService, IIngredientDetailAppService
    {
        private readonly IRepository<IngredientDetail, int> _ingredientDetailRepository;

        public IngredientDetailAppService(IRepository<IngredientDetail, int> ingredientDetailRepository)
        {
            _ingredientDetailRepository = ingredientDetailRepository;
        }

        [HttpGet]
        [Route("by-recipe-id/{recipeId}")]
        [Authorize]
        public async Task<List<IngredientDetailDto>> GetByRecipeIdAsync(string recipeId)
        {
            var queryable = await _ingredientDetailRepository.GetQueryableAsync();

            return await queryable
                .Where(x => x.RecipeId == recipeId)
                .AsNoTracking()
                .Select(x => new IngredientDetailDto
                {
                    Id = x.Id,
                    RecipeId = x.RecipeId,
                    Text = x.Text,
                    IsValid = x.IsValid
                })
                .ToListAsync();
        }

        [HttpGet]
        [Route("unique-ingredients")]
        [Authorize]
        public async Task<List<string>> GetAllUniqueIngredientsAsync()
        {
            var queryable = await _ingredientDetailRepository.GetQueryableAsync();

            var allIngredients = await queryable
                .Where(x => x.IsValid)
                .Select(x => x.Text.ToLower().Trim())
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            return allIngredients;
        }

        [HttpGet]
        [Route("search-ingredients")]
        [Authorize]
        public async Task<List<string>> SearchIngredientsAsync([FromQuery] string query, [FromQuery] int maxResults = 20)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
            {
                return [];
            }

            var normalizedQuery = query.Trim().ToLower();
            var queryable = await _ingredientDetailRepository.GetQueryableAsync();

            var matchingIngredients = await queryable
                .Where(x => x.IsValid && x.Text.ToLower().Contains(normalizedQuery))
                .Select(x => x.Text.ToLower().Trim())
                .Distinct()
                .OrderBy(x => x.StartsWith(normalizedQuery) ? 0 : 1)
                .ThenBy(x => x.Length)
                .ThenBy(x => x)
                .Take(maxResults)
                .ToListAsync();

            return matchingIngredients;
        }
    }
}
