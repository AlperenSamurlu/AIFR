import type { RecipeFilterInput, SuggestMeDto } from './dtos/models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class SuggestMeService {
  apiName = 'Default';
  

  getPersonalizedRecommendations = (input: RecipeFilterInput, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SuggestMeDto[]>({
      method: 'POST',
      url: '/api/app/suggest-me/personalized',
      body: input,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
