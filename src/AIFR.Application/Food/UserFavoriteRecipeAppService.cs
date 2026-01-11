using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using AIFR.Food.Interface;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using AIFR.Recipes;
using Microsoft.AspNetCore.Authorization;
using System.Linq;

namespace AIFR.Food
{
    public class UserFavoriteRecipeAppService : ApplicationService, IUserFavoriteRecipeAppService
    {
        private readonly IRepository<UserFavoriteRecipe, int> _favoriteRepository;

        public UserFavoriteRecipeAppService(IRepository<UserFavoriteRecipe, int> favoriteRepository)
        {
            _favoriteRepository = favoriteRepository;
        }

        [Authorize(RecipePermissions.Favorites.View)]
        public async Task<List<UserFavoriteRecipeDto>> GetByUserIdAsync(Guid userId)
        {
            var queryable = await _favoriteRepository.GetQueryableAsync();

            return await queryable
                .Where(x => x.UserId == userId)
                .Select(x => new UserFavoriteRecipeDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    RecipeId = x.RecipeId,
                    CreatedTime = x.CreatedTime
                })
                .ToListAsync();
        }

        [Authorize(RecipePermissions.Favorites.Add)]
        public async Task AddToFavoritesAsync(Guid userId, string recipeId)
        {
            var exists = await _favoriteRepository.AnyAsync(
                x => x.UserId == userId && x.RecipeId == recipeId
            );

            if (!exists)
            {
                var newFav = new UserFavoriteRecipe
                {
                    UserId = userId,
                    RecipeId = recipeId,
                    CreatedTime = Clock.Now
                };

                await _favoriteRepository.InsertAsync(newFav, autoSave: true);
            }
        }

        [Authorize(RecipePermissions.Favorites.Remove)]
        public async Task RemoveFromFavoritesAsync(Guid userId, string recipeId)
        {
            await _favoriteRepository.DeleteAsync(
                x => x.UserId == userId && x.RecipeId == recipeId
            );
        }
    }
}
