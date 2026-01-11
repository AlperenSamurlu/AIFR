import type { IngredientDto } from './dtos/models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class IngredientService {
  apiName = 'Default';
  

  getByRecipeId = (recipeId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, IngredientDto[]>({
      method: 'GET',
      url: `/api/app/ingredient/by-recipe-id/${recipeId}`,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
