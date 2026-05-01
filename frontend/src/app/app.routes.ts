import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/create/create.component')
      .then(m => m.CreateComponent)
  },
  {
    path: 'p/:code',
    loadComponent: () => import('./pages/view/view.component')
      .then(m => m.ViewComponent)
  },
  {
    path: '**',
    redirectTo: ''
  }
];