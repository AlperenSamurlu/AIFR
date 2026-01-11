import type { UserFavoriteRecipeDto } from './dtos/models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class UserFavoriteRecipeService {
  apiName = 'Default';
  

  addToFavorites = (userId: string, recipeId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/user-favorite-recipe/to-favorites',
      params: { userId, recipeId },
    },
    { apiName: this.apiName,...config });
  

  getByUserId = (userId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, UserFavoriteRecipeDto[]>({
      method: 'GET',
      url: `/api/app/user-favorite-recipe/by-user-id/${userId}`,
    },
    { apiName: this.apiName,...config });
  

  removeFromFavorites = (userId: string, recipeId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: '/api/app/user-favorite-recipe/from-favorites',
      params: { userId, recipeId },
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
