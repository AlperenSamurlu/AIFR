using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace AIFR.Food.RecipeManagement
{
    public abstract class RecipeBaseService : ApplicationService
    {
        protected readonly IRepository<Recipe, string> _recipeRepository;
        protected readonly IRepository<RecipeImage, int> _recipeImageRepository;
        protected readonly IRepository<IngredientDetail, int> _ingredientDetailRepository;

        protected RecipeBaseService(
            IRepository<Recipe, string> recipeRepository,
            IRepository<RecipeImage, int> recipeImageRepository,
            IRepository<IngredientDetail, int> ingredientDetailRepository)
        {
            _recipeRepository = recipeRepository;
            _recipeImageRepository = recipeImageRepository;
            _ingredientDetailRepository = ingredientDetailRepository;
        }

        protected async Task<Recipe> GetRecipeByIdAsync(string id, params Expression<Func<Recipe, object>>[] includes)
        {
            var queryable = await _recipeRepository.WithDetailsAsync(includes);
            return await queryable.Where(r => r.Id == id).FirstOrDefaultAsync();
        }

        protected async Task<Recipe> GetRecipeBasicAsync(string id)
        {
            return await _recipeRepository.GetAsync(id);
        }

        protected async Task<Recipe> GetRecipeFullDetailsAsync(string id)
        {
            return await GetRecipeByIdAsync(id,
                r => r.Ingredients,
                r => r.Instructions,
                r => r.RecipeImages,
                r => r.IngredientDetails);
        }

        protected async Task<List<Recipe>> GetMultipleRecipesAsync(List<string> ids, params Expression<Func<Recipe, object>>[] includes)
        {
            var queryable = await _recipeRepository.WithDetailsAsync(includes);
            return await queryable.Where(r => ids.Contains(r.Id)).ToListAsync();
        }

        protected async Task<RecipeDto> GetRecipeDtoAsync(string id)
        {
            var recipe = await GetRecipeFullDetailsAsync(id);
            return recipe == null ? throw new EntityNotFoundException(typeof(Recipe), id) : ObjectMapper.Map<Recipe, RecipeDto>(recipe);
        }

        protected async Task<PagedResultDto<Recipe>> GetPagedRecipesAsync(
            int skipCount,
            int maxResultCount,
            string sorting = null)
        {
            var totalCount = await _recipeRepository.CountAsync();
            var items = await _recipeRepository.GetPagedListAsync(skipCount, maxResultCount, sorting);
            return new PagedResultDto<Recipe>(totalCount, items.ToList());
        }

        protected async Task<List<string>> GetRandomRecipeIdsAsync(int count = 6, List<string> selectedIngredients = null)
        {
            var queryable = await _recipeRepository.GetQueryableAsync();

            if (selectedIngredients != null && selectedIngredients.Count != 0)
            {
                var filteredRecipeIds = await ApplyIngredientFilterAsync(selectedIngredients);
                queryable = queryable.Where(r => filteredRecipeIds.Contains(r.Id));
            }

            var totalCount = await queryable.CountAsync();
            if (totalCount == 0) return [];

            var random = new Random();
            var skipCount = random.Next(0, Math.Max(1, totalCount - count));

            return await queryable
                .Skip(skipCount)
                .Take(count)
                .Select(x => x.Id)
                .ToListAsync();
        }

        protected async Task<Recipe> GetRecipeWithValidationAsync(string id)
        {
            var recipe = await GetRecipeBasicAsync(id);
            return recipe ?? throw new EntityNotFoundException(typeof(Recipe), id);
        }

        protected async Task<List<string>> ApplyIngredientFilterAsync(List<string> selectedIngredients)
        {
            if (selectedIngredients == null || selectedIngredients.Count == 0)
            {
                return [];
            }

            var normalizedIngredients = selectedIngredients
                .Select(i => i.Trim().ToLower())
                .Where(i => !string.IsNullOrWhiteSpace(i))
                .Distinct()
                .ToList();

            if (normalizedIngredients.Count == 0)
            {
                return [];
            }

            var ingredientQueryable = await _ingredientDetailRepository.GetQueryableAsync();

            var recipeIds = await ingredientQueryable
                .Where(id => id.IsValid && normalizedIngredients.Contains(id.Text.ToLower()))
                .GroupBy(id => id.RecipeId)
                .Where(g => normalizedIngredients.All(selectedIng =>
                    g.Any(ingredient => ingredient.Text.ToLower() == selectedIng)))
                .Select(g => g.Key)
                .ToListAsync();

            return recipeIds;
        }
    }
}