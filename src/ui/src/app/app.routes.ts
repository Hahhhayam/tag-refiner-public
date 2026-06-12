import { Routes } from '@angular/router';
import { authGuard } from '../shared/auth/auth.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('../pages/home/home.page').then(m => m.HomePageComponent),
  },
  {
    path: 'login',
    loadComponent: () => import('../pages/login/login.page').then(m => m.LoginPageComponent),
  },
  {
    path: 'register',
    loadComponent: () => import('../pages/register/register.page').then(m => m.RegisterPageComponent),
  },
  {
    path: 'profile',
    canActivate: [authGuard],
    loadComponent: () => import('../pages/own-profile/own-profile.page').then(m => m.OwnProfilePageComponent),
  },
  {
    path: 'profiles/:userId',
    loadComponent: () => import('../pages/public-profile/public-profile.page').then(m => m.PublicProfilePageComponent),
  },
  {
    path: 'search',
    loadComponent: () => import('../pages/search/search.page').then(m => m.SearchPageComponent),
  },
  {
    path: 'playground/tag-chip',
    loadComponent: () =>
      import('../pages/_playground/tag-chip-playground.page').then(m => m.TagChipPlaygroundPageComponent),
  },
  {
    path: '**',
    redirectTo: '',
  },
];
