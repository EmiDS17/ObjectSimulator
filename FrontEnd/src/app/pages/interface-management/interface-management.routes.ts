import { Routes } from '@angular/router';

export const interfaceManagementRoutes: Routes = [
  {
    path: 'create-interface',
    loadComponent: () => import('./create-interface.component').then(m => m.CreateInterfaceComponent)
  },
  {
    path: 'interface-list',
    loadComponent: () => import('./interface-list.component').then(m => m.InterfaceListComponent)
  }
]; 