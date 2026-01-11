import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';
import type { RandomRecipeDto, RecipeFilterInput } from '../dtos/models';

@Injectable({
  providedIn: 'root',
})
export class RecipeRecommendationService {
  apiName = 'Default';
  

  getRandomRecipes = (input: RecipeFilterInput, config?: Partial<Rest.Config>) =>
    this.restService.request<any, RandomRecipeDto[]>({
      method: 'POST',
      url: '/api/app/recipe-recommendation/random',
      body: input,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
