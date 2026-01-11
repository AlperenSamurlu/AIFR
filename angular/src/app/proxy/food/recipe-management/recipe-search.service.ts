import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';
import type { RecipeDto, RecipeSearchDto, RecipeSearchInput } from '../dtos/models';

@Injectable({
  providedIn: 'root',
})
export class RecipeSearchService {
  apiName = 'Default';
  

  getSearchResultDetail = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, RecipeDto>({
      method: 'GET',
      url: `/api/app/recipe-search/${id}/search-result-detail`,
    },
    { apiName: this.apiName,...config });
  

  search = (input: RecipeSearchInput, config?: Partial<Rest.Config>) =>
    this.restService.request<any, RecipeSearchDto[]>({
      method: 'POST',
      url: '/api/app/recipe-search/search',
      body: input,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
