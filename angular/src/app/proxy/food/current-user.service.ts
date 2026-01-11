import type { CurrentUserInfoDto } from './dtos/models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class CurrentUserService {
  apiName = 'Default';
  

  getInfo = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, CurrentUserInfoDto>({
      method: 'GET',
      url: '/api/app/current-user/info',
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
