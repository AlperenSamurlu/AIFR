using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using AIFR.Food.Interface;
using AIFR.Food.RecipeManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace AIFR.Food
{
    [RemoteService(Name = "Default")]
    [Route("api/app/suggest-me")]
    public class SuggestMeAppService : RecipeBaseService, ISuggestMeAppService
    {
        private readonly IRepository<UserFavoriteRecipe, int> _favoriteRepository;
        private readonly IRepository<RecipeVector, string> _vectorRepository;
        private readonly string _connectionString;

        public SuggestMeAppService(
            IRepository<Recipe, string> recipeRepository,
            IRepository<UserFavoriteRecipe, int> favoriteRepository,
            IRepository<RecipeVector, string> vectorRepository,
            IRepository<RecipeImage, int> imageRepository,
            IRepository<IngredientDetail, int> ingredientDetailRepository,
            IConfiguration configuration)
        : base(recipeRepository, imageRepository, ingredientDetailRepository)
        {
            _favoriteRepository = favoriteRepository;
            _vectorRepository = vectorRepository;
            _connectionString = configuration.GetConnectionString("Default");
        }

        [HttpPost]
        [Route("personalized")]
        [Authorize]
        public async Task<List<SuggestMeDto>> GetPersonalizedRecommendationsAsync(RecipeFilterInput input)
        {
            var userId = CurrentUser.GetId();
            var count = 10;

            var favoriteQueryable = await _favoriteRepository.GetQueryableAsync();
            var favoriteRecipeIds = await favoriteQueryable
                .Where(x => x.UserId == userId)
                .Select(x => x.RecipeId)
                .ToListAsync();

            if (favoriteRecipeIds.Count == 0)
            {
                throw new UserFriendlyException(
                    "To receive personalized recommendations, please add your favorite recipes first."
                );
            }

            var vectorQueryable = await _vectorRepository.GetQueryableAsync();
            var favoriteVectors = await vectorQueryable
                .Where(x => favoriteRecipeIds.Contains(x.Id))
                .Select(x => x.ContentVector)
                .ToListAsync();

            if (!favoriteVectors.Any())
            {
                throw new UserFriendlyException(
                    "No vector data found for your favorite recipes. Please try again later."
                );
            }

            var avgVector = CalculateAverageVector(favoriteVectors);

            var validIngredients = input?.SelectedIngredients?
                .Where(i => !string.IsNullOrWhiteSpace(i))
                .ToList();

            var recommendations = await GetSimilarRecipesByVectorAsync(
                avgVector,
                favoriteRecipeIds,
                count,
                validIngredients?.Any() == true ? validIngredients : null
            );

            return recommendations;
        }

        private static Pgvector.Vector CalculateAverageVector(List<Pgvector.Vector> vectors)
        {
            if (vectors.Count == 0)
            {
                throw new InvalidOperationException("The vector list cannot be empty");
            }

            var firstArray = vectors[0].ToArray();
            var dimension = firstArray.Length;
            var avgArray = new float[dimension];
            var vectorCount = vectors.Count;

            Array.Copy(firstArray, avgArray, dimension);

            for (int j = 1; j < vectorCount; j++)
            {
                var currentArray = vectors[j].ToArray();
                for (int i = 0; i < dimension; i++)
                {
                    avgArray[i] += currentArray[i];
                }
            }

            for (int i = 0; i < dimension; i++)
            {
                avgArray[i] /= vectorCount;
            }

            return new Pgvector.Vector(avgArray);
        }

        private async Task<List<SuggestMeDto>> GetSimilarRecipesByVectorAsync(
            Pgvector.Vector targetVector,
            List<string> excludeRecipeIds,
            int count,
            List<string> selectedIngredients = null)
        {
            List<string> recipeIds;

            if (selectedIngredients != null && selectedIngredients.Count != 0)
            {
                recipeIds = await GetSimilarRecipeIdsWithIngredientFilterAsync(
                    targetVector,
                    excludeRecipeIds,
                    selectedIngredients,
                    count
                );
            }
            else
            {
                var recipesWithScores = await GetSimilarRecipeIdsByVectorAsync(targetVector, excludeRecipeIds, count);
                recipeIds = recipesWithScores.Select(r => r.RecipeId).ToList();
            }

            if (recipeIds.Count == 0)
            {
                return [];
            }

            var recipes = await GetMultipleRecipesAsync(recipeIds, r => r.RecipeImages, r => r.IngredientDetails);

            return ObjectMapper.Map<List<Recipe>, List<SuggestMeDto>>(recipes);
        }

        private async Task<List<string>> GetSimilarRecipeIdsWithIngredientFilterAsync(
            Pgvector.Vector targetVector,
            List<string> excludeRecipeIds,
            List<string> selectedIngredients,
            int count)
        {
            var normalizedIngredients = selectedIngredients
                .Select(i => i.Trim().ToLower())
                .Where(i => !string.IsNullOrWhiteSpace(i))
                .Distinct()
                .ToList();

            if (normalizedIngredients.Count == 0)
            {
                var results = await GetSimilarRecipeIdsByVectorAsync(targetVector, excludeRecipeIds, count);
                return results.Select(r => r.RecipeId).ToList();
            }

            var ingredientConditions = normalizedIngredients
                .Select((_, i) => $@"
                    EXISTS (
                        SELECT 1 
                        FROM ""IngredientDetails"" id{i}
                        WHERE id{i}.""RecipeId"" = rv.""Id""
                          AND id{i}.""IsValid"" = true
                          AND LOWER(id{i}.""Text"") = @Ingredient{i}
                    )")
                .ToList();

            var sql = $@"
                SELECT 
                    rv.""Id"" as RecipeId,
                    (1 - (rv.""ContentVector"" <=> @TargetVector)) as SimilarityScore
                FROM ""RecipeVectors"" rv
                WHERE rv.""Id"" != ALL(@ExcludeIds)
                  AND {string.Join(" AND ", ingredientConditions)}
                ORDER BY rv.""ContentVector"" <=> @TargetVector
                LIMIT @Count
            ";

            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new NpgsqlCommand(sql, connection);

            for (int i = 0; i < normalizedIngredients.Count; i++)
            {
                command.Parameters.AddWithValue($"Ingredient{i}", normalizedIngredients[i]);
            }

            command.Parameters.AddWithValue("ExcludeIds", excludeRecipeIds.ToArray());
            command.Parameters.AddWithValue("TargetVector", targetVector);
            command.Parameters.AddWithValue("Count", count);

            var recipeIds = new List<string>();
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                recipeIds.Add(reader.GetString(0));
            }

            return recipeIds;
        }

        private async Task<List<(string RecipeId, double SimilarityScore)>> GetSimilarRecipeIdsByVectorAsync(
            Pgvector.Vector targetVector,
            List<string> excludeRecipeIds,
            int count)
        {
            var sql = @"
                SELECT 
                    rv.""Id"" as RecipeId,
                    (1 - (rv.""ContentVector"" <=> @TargetVector)) as SimilarityScore
                FROM ""RecipeVectors"" rv
                WHERE rv.""Id"" != ALL(@ExcludeIds)
                ORDER BY rv.""ContentVector"" <=> @TargetVector
                LIMIT @Count
            ";

            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("ExcludeIds", excludeRecipeIds.ToArray());
            command.Parameters.AddWithValue("TargetVector", targetVector);
            command.Parameters.AddWithValue("Count", count);

            var results = new List<RecipeSimilarityResult>();
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                results.Add(new RecipeSimilarityResult
                {
                    RecipeId = reader.GetString(0),
                    SimilarityScore = reader.GetDouble(1)
                });
            }

            return results.Select(r => (r.RecipeId, r.SimilarityScore)).ToList();
        }

        private class RecipeSimilarityResult
        {
            public string RecipeId { get; set; }
            public double SimilarityScore { get; set; }
        }
    }
}