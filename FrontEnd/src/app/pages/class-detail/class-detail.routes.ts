import { Routes } from '@angular/router';

export const classDetailRoutes: Routes = [
  {
    path: 'classes/:id',
    loadComponent: () => import('./class-detail.component').then(m => m.ClassDetailComponent)
  }
]; 