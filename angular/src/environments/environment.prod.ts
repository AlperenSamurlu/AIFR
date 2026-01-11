import { Environment } from '@abp/ng.core';

// Frontend'in çalışacağı adres
const baseUrl = 'https://aifr.alperensamurlu.com';

// Backend'in (API) çalışacağı adres
const apiUrl = 'https://api-aifr.alperensamurlu.com';

const oAuthConfig = {
  issuer: apiUrl + '/',
  redirectUri: baseUrl,
  clientId: 'AIFR_App',
  responseType: 'code',
  scope: 'offline_access AIFR',
  requireHttps: true,
};

export const environment = {
  production: true,
  application: {
    baseUrl,
    name: 'AIFR',
    logoUrl: '',
  },
  oAuthConfig,
  apis: {
    default: {
      url: apiUrl,
      rootNamespace: 'AIFR',
    },
    AbpAccountPublic: {
      url: oAuthConfig.issuer,
      rootNamespace: 'AbpAccountPublic',
    },
  },
} as Environment;