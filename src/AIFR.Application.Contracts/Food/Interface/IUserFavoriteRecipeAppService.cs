using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using Volo.Abp.Application.Services;

namespace AIFR.Food.Interface
{
    public interface IUserFavoriteRecipeAppService : IApplicationService
    {
        Task<List<UserFavoriteRecipeDto>> GetByUserIdAsync(Guid userId);
        Task AddToFavoritesAsync(Guid userId, string recipeId);
        Task RemoveFromFavoritesAsync(Guid userId, string recipeId);
    }
}
