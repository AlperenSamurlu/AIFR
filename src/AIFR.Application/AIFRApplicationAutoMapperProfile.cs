using AutoMapper;
using AIFR.Food.DTOs;
using AIFR.Food;
using System.Linq;

namespace AIFR;

public class AIFRApplicationAutoMapperProfile : Profile
{
    public AIFRApplicationAutoMapperProfile()
    {
        // Recipe <-> DTO
        CreateMap<Recipe, RecipeDto>().ReverseMap();
        CreateMap<CreateUpdateRecipeDto, Recipe>();
        CreateMap<Recipe, RandomRecipeDto>().ReverseMap();

        // Ingredient <-> DTO
        CreateMap<Ingredient, IngredientDto>().ReverseMap();
        CreateMap<CreateIngredientDto, Ingredient>();

        // Instruction <-> DTO
        CreateMap<Instruction, InstructionDto>().ReverseMap();
        CreateMap<CreateInstructionDto, Instruction>();

        // RecipeImage <-> DTO
        CreateMap<RecipeImage, RecipeImageDto>().ReverseMap();

        // IngredientDetail <-> DTO
        CreateMap<IngredientDetail, IngredientDetailDto>().ReverseMap();

        // UserFavoriteRecipe <-> DTO
        CreateMap<UserFavoriteRecipe, UserFavoriteRecipeDto>().ReverseMap();

        // RecipeSearchDto mapping
        CreateMap<Recipe, RecipeSearchDto>()
            .ForMember(dest => dest.ImageUrl,
                opt => opt.MapFrom(src => src.RecipeImages != null && src.RecipeImages.Any()
                    ? src.RecipeImages.FirstOrDefault().ImageUrl
                    : ""));

        // SuggestMeDto mapping
        CreateMap<Recipe, SuggestMeDto>()
            .ForMember(dest => dest.PreviewImageUrl,
                opt => opt.MapFrom(src => src.RecipeImages != null && src.RecipeImages.Any()
                    ? src.RecipeImages.FirstOrDefault().ImageUrl
                    : ""));
    }
}
