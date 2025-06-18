import { Routes } from '@angular/router';

export const executionRoutes: Routes = [
  {
    path: 'execute-method',
    loadComponent: () => import('./execute-method.component').then(m => m.ExecuteMethodComponent)
  },
  {
    path: 'execute-method/:id',
    loadComponent: () => import('./execute-method.component').then(m => m.ExecuteMethodComponent)
  }
]; 