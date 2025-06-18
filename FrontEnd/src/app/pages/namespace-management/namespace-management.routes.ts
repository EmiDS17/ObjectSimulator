import { Routes } from '@angular/router';

export const namespaceManagementRoutes: Routes = [
  {
    path: 'create-namespace',
    loadComponent: () => import('./create-namespace.component').then(m => m.CreateNamespaceComponent)
  }
]; 