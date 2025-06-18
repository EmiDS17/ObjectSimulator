import { Routes } from '@angular/router';

export const classManagementRoutes: Routes = [
  {
    path: 'create-class',
    loadComponent: () => import('./create-class.component').then(m => m.CreateClassComponent)
  },
  {
    path: 'class-list',
    loadComponent: () => import('./class-list.component').then(m => m.ClassListComponent)
  },
  {
    path: 'add-attribute/:className',
    loadComponent: () => import('./add-attribute.component').then(m => m.AddAttributeComponent)
  },
  {
    path: 'add-method/:className',
    loadComponent: () => import('./add-method.component').then(m => m.AddMethodComponent)
  },
  {
    path: 'implement-interface/:className',
    loadComponent: () => import('./implement-interface.component').then(m => m.ImplementInterfaceComponent)
  }
]; 