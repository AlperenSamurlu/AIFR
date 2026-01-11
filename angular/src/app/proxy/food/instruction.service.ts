import type { InstructionDto } from './dtos/models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class InstructionService {
  apiName = 'Default';
  

  getByRecipeId = (recipeId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, InstructionDto[]>({
      method: 'GET',
      url: `/api/app/instruction/by-recipe-id/${recipeId}`,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
