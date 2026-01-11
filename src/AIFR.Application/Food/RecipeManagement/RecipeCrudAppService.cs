using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using AIFR.Food.Interface.IRecipeAppService;
using AIFR.Recipes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace AIFR.Food.RecipeManagement
{
    [RemoteService(Name = "Default")]
    [Route("api/app/recipes")]
    public class RecipeCrudAppService : RecipeBaseService, IRecipeCrudAppService
    {
        public RecipeCrudAppService(
            IRepository<Recipe, string> recipeRepository,
            IRepository<RecipeImage, int> recipeImageRepository,
            IRepository<IngredientDetail, int> ingredientDetailRepository)
            : base(recipeRepository, recipeImageRepository, ingredientDetailRepository)
        {
        }

        [HttpGet]
        [Route("{id}")]
        [Authorize]
        public async Task<RecipeDto> GetAsync(string id)
        {
            return await GetRecipeDtoAsync(id);
        }

        [HttpGet]
        [Authorize]
        public async Task<PagedResultDto<RecipeDto>> GetPagedListAsync(PagedAndSortedResultRequestDto input)
        {
            var pagedResult = await GetPagedRecipesAsync(input.SkipCount, input.MaxResultCount, input.Sorting);

            return new PagedResultDto<RecipeDto>(
                pagedResult.TotalCount,
                ObjectMapper.Map<IReadOnlyList<Recipe>, List<RecipeDto>>(pagedResult.Items)
            );
        }

        [HttpPost]
        [Authorize(RecipePermissions.Recipes.Create)]
        public async Task<RecipeDto> CreateAsync(CreateUpdateRecipeDto input)
        {
            var recipe = new Recipe(Guid.NewGuid().ToString());
            ObjectMapper.Map(input, recipe);
            var inserted = await _recipeRepository.InsertAsync(recipe);
            return ObjectMapper.Map<Recipe, RecipeDto>(inserted);
        }

        [HttpPut]
        [Route("{id}")]
        [Authorize(RecipePermissions.Recipes.Edit)]
        public async Task<RecipeDto> UpdateAsync(string id, CreateUpdateRecipeDto input)
        {
            var recipe = await GetRecipeWithValidationAsync(id);
            ObjectMapper.Map(input, recipe);
            var updated = await _recipeRepository.UpdateAsync(recipe);
            return ObjectMapper.Map<Recipe, RecipeDto>(updated);
        }

        [HttpDelete]
        [Route("{id}")]
        [Authorize(RecipePermissions.Recipes.Delete)]
        public async Task DeleteAsync(string id)
        {
            await GetRecipeWithValidationAsync(id);
            await _recipeRepository.DeleteAsync(id);
        }
    }
}