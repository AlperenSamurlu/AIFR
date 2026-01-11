import { authGuard, permissionGuard } from '@abp/ng.core';
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { redirectGuard } from './guards/redirect.guard';

const routes: Routes = [
  
  {
    path: '',
    canActivate: [redirectGuard],
    children: [],
    data: { layout: 'application' } ,
  },
  {
    path: 'welcome',
    loadChildren: () =>
      import('./welcome/welcome.module').then(m => m.WelcomeModule),
    data: { layout: 'application' } ,
    
  },
  {
    path: 'home',
    loadChildren: () =>
    import('./home/home.module').then(m => m.HomeModule),
    canActivate: [authGuard],
    data: { layout: 'application' } 
  },
  {
    path: 'recipes/:id',
    loadChildren: () => import('./recipe/recipe.module').then(m => m.RecipeModule),
    canActivate: [authGuard],
    data: { layout: 'application' }
  },
  {
    path: 'account',
    loadChildren: () => import('@abp/ng.account').then(m => m.AccountModule.forLazy()),
    data: { layout: 'application' } ,
  },
  {
    path: 'identity',
    loadChildren: () => import('@abp/ng.identity').then(m => m.IdentityModule.forLazy()),
    data: { layout: 'application' } ,
  },
  {
    path: 'tenant-management',
    loadChildren: () =>
      import('@abp/ng.tenant-management').then(m => m.TenantManagementModule.forLazy()),
    data: { layout: 'application' } ,
  },
  {
    path: 'setting-management',
    loadChildren: () =>
      import('@abp/ng.setting-management').then(m => m.SettingManagementModule.forLazy()),
    data: { layout: 'application' } ,
  },
  { path: 'explore', 
    loadChildren: () => import('./explore/explore.module').then(m => m.ExploreModule),
    canActivate: [authGuard],
    data: { layout: 'application' } ,
  },
  {
    path: 'favorites',
    loadChildren: () => import('./favorites/favorites.module').then(m => m.FavoritesModule),
    canActivate: [authGuard],
    data: { layout: 'application' } ,
  },
  
  { 
    path: 'search',
    loadChildren: () => import('./search/search.module').then(m => m.SearchModule),
    canActivate: [authGuard],
    data: { layout: 'application' } ,
  },
  {
    path: 'recommendations',
    loadChildren: () => import('./suggest-me/suggest-me.module').then(m => m.SuggestMeModule),
    canActivate: [authGuard],
    data: { layout: 'application' },
  }

];


@NgModule({
  imports: [RouterModule.forRoot(routes, {})],
  exports: [RouterModule],
})
export class AppRoutingModule {}
