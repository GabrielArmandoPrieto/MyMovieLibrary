import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';
import { publicGuard } from './core/guards/public.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./features/login/login.page').then( m => m.LoginPage),
    canActivate: [publicGuard]
  },
  {
    path: 'search',
    canActivate: [authGuard],
    loadComponent: () => import('./features/search/search.page').then( m => m.SearchPage)
  },
  {
    path: '',
    redirectTo: 'search',
    pathMatch: 'full',
  },
  {
    path: 'movie/:id',
    canActivate: [authGuard],
    loadComponent: () => import('./features/movie/movie.page').then( m => m.MoviePage)
  },
  {
    path: 'series/:id',
    canActivate: [authGuard],
    loadComponent: () => import('./features/series/series.page').then( m => m.SeriesPage)
  },
  {
    path: 'season/:id',
    canActivate: [authGuard],
    loadComponent: () => import('./features/season/season.page').then( m => m.SeasonPage)
  },
  {
    path: 'episode/:id',
    canActivate: [authGuard],
    loadComponent: () => import('./features/episode/episode.page').then( m => m.EpisodePage)
  },
  {
    path: 'person/:id',
    canActivate: [authGuard],
    loadComponent: () => import('./features/person/person.page').then( m => m.PersonPage)
  },
  {
    path: 'bookmarks',
    canActivate: [authGuard],
    loadComponent: () => import('./features/bookmarks/bookmarks.page').then( m => m.BookmarksPage)
  },
  {
    path: 'directories',
    canActivate: [authGuard],
    loadComponent: () => import('./features/directories/directories.page').then( m => m.DirectoriesPage)
  },
  {
    path: 'directories/:id',
    canActivate: [authGuard],
    loadComponent: () => import('./features/directories/directories.page').then( m => m.DirectoriesPage)
  },
  {
    path: 'cds',
    canActivate: [authGuard],
    loadComponent: () => import('./features/cds/cds.page').then( m => m.CdsPage)
  },
  {
    path: 'cds/:id',
    canActivate: [authGuard],
    loadComponent: () => import('./features/cds/cds.page').then( m => m.CdsPage)
  },
  // {
  //   path: 'search',
  //   canActivate: [authGuard],
  //   loadComponent: () => import('./features/person/search.page').then( m => m.SearchPage)
  // }



  // {
  //   path: 'login',
  //   loadComponent: () => import('./features/login/login.page').then(m => m.LoginPage)
  // },
  // {
  //   path: 'dashboard',
  //   canActivate: [authGuard],
  //   loadComponent: () => import('./features/dashboard/dashboard.page').then(m => m.DashboardPage)
  // },
  // {
  //   path: 'admin-panel',
  //   canActivate: [authGuard],
  //   // 🛡️ TypeScript te exigirá valores válidos dentro de ('Admin' | 'User' | 'Guest')
  //   data: { roles: ['Admin'] as Role[] },
  //   loadComponent: () => import('./features/admin/admin.page').then(m => m.AdminPage)
  // },
  // {
  //   path: 'movies',
  //   canActivate: [authGuard],
  //   data: { roles: ['Admin', 'User'] as Role[] },
  //   loadComponent: () => import('./features/movies/movies.page').then(m => m.MoviesPage)
  // },
  // {
  //   path: 'forbidden',
  //   loadComponent: () => import('./features/forbidden/forbidden.page').then(m => m.ForbiddenPage)
  // }
];
