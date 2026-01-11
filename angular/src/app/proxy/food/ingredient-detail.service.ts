import type { IngredientDetailDto } from './dtos/models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class IngredientDetailService {
  apiName = 'Default';
  

  getAllUniqueIngredients = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, string[]>({
      method: 'GET',
      url: '/api/app/ingredient-detail/unique-ingredients',
    },
    { apiName: this.apiName,...config });
  

  getByRecipeId = (recipeId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, IngredientDetailDto[]>({
      method: 'GET',
      url: `/api/app/ingredient-detail/by-recipe-id/${recipeId}`,
    },
    { apiName: this.apiName,...config });
  

  searchIngredients = (query: string, maxResults: number = 20, config?: Partial<Rest.Config>) =>
    this.restService.request<any, string[]>({
      method: 'GET',
      url: '/api/app/ingredient-detail/search-ingredients',
      params: { query, maxResults },
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
