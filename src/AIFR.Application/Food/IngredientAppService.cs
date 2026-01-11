using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using AIFR.Food.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace AIFR.Food
{
    public class IngredientAppService : ApplicationService, IIngredientAppService
    {
        private readonly IRepository<Ingredient, int> _ingredientRepository;

        public IngredientAppService(IRepository<Ingredient, int> ingredientRepository)
        {
            _ingredientRepository = ingredientRepository;
        }

        [Authorize]
        public async Task<List<IngredientDto>> GetByRecipeIdAsync(string recipeId)
        {
            var queryable = await _ingredientRepository.GetQueryableAsync();

            return await queryable
                .Where(i => i.RecipeId == recipeId)
                .AsNoTracking()
                .Select(i => new IngredientDto
                {
                    Id = i.Id,
                    RecipeId = i.RecipeId,
                    Text = i.Text
                })
                .ToListAsync();
        }
    }
}
