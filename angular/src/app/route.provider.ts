import { RoutesService, eLayoutType } from '@abp/ng.core';
import { inject, provideAppInitializer } from '@angular/core';

export const APP_ROUTE_PROVIDER = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];

function configureRoutes() {
  const routes = inject(RoutesService);
  routes.add([
      {
        path: '/home',
        name: 'Home',
        iconClass: 'fas fa-home',
        order: 1,
        layout: eLayoutType.application,
       
      },
      {
        path: '/explore',
        name: 'Explore',
        iconClass: 'fas fa-compass',
        order: 2,
        layout: eLayoutType.application,
      },
      {
        path: '/favorites',
        name: 'My Favorites',
        iconClass: 'fas fa-star',
        order: 3,
        layout: eLayoutType.application,
      },
      
      {
        path: '/search',
        name: 'Search',
        iconClass: 'fas fa-search',
        order: 4,
        layout: eLayoutType.application,
      },
      {
        path: '/recommendations',
        name: 'Suggest Me',
        iconClass: 'fas fa-robot',
        order: 5,
        layout: eLayoutType.application,
      },
     
      {
        path: '/recipes',
        name: 'Details', 
        layout: eLayoutType.application,
        invisible: true, 
      },
  ]);
}
