import type { EntityDto } from '@abp/ng.core';

export interface CurrentUserInfoDto {
  name?: string;
}

export interface IngredientDetailDto extends EntityDto<number> {
  recipeId?: string;
  text?: string;
  isValid: boolean;
}

export interface IngredientDto extends EntityDto<number> {
  recipeId?: string;
  text?: string;
}

export interface InstructionDto extends EntityDto<number> {
  recipeId?: string;
  stepOrder: number;
  text?: string;
}

export interface RecipeFilterInput {
  selectedIngredients: string[];
}

export interface SuggestMeDto extends EntityDto<string> {
  title?: string;
  previewImageUrl?: string;
}

export interface UserFavoriteRecipeDto extends EntityDto<number> {
  userId?: string;
  recipeId?: string;
  createdTime?: string;
}

export interface CreateIngredientDto {
  text: string;
}

export interface CreateInstructionDto {
  stepOrder: number;
  text: string;
}

export interface CreateUpdateRecipeDto {
  title: string;
  url?: string;
  partition?: string;
  ingredients: CreateIngredientDto[];
  instructions: CreateInstructionDto[];
}

export interface RandomRecipeDto extends EntityDto<string> {
  title?: string;
  recipeImages: RecipeImageDto[];
  ingredientDetails: IngredientDetailDto[];
  previewImageUrl?: string;
}

export interface RecipeDto extends EntityDto<string> {
  title?: string;
  url?: string;
  partition?: string;
  createdTime?: string;
  ingredients: IngredientDto[];
  instructions: InstructionDto[];
  recipeImages: RecipeImageDto[];
  ingredientDetails: IngredientDetailDto[];
}

export interface RecipeImageDto extends EntityDto<number> {
  recipeId?: string;
  imageId?: string;
  imageUrl?: string;
}

export interface RecipeSearchDto {
  id?: string;
  title?: string;
  imageUrl?: string;
}

export interface RecipeSearchInput extends RecipeFilterInput {
  query?: string;
}
