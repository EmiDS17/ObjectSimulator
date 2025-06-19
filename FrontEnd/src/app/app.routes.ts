import { Routes } from '@angular/router';

export const routes: Routes = [
  // Class Management Routes
  {
    path: '',
    loadChildren: () => import('./pages/class-management/class-management.routes').then(m => m.classManagementRoutes)
  },
  
  // Interface Management Routes
  {
    path: '',
    loadChildren: () => import('./pages/interface-management/interface-management.routes').then(m => m.interfaceManagementRoutes)
  },
  
  // Namespace Management Routes
  {
    path: '',
    loadChildren: () => import('./pages/namespace-management/namespace-management.routes').then(m => m.namespaceManagementRoutes)
  },
  
  // Execution Routes
  {
    path: '',
    loadChildren: () => import('./pages/execution/execution.routes').then(m => m.executionRoutes)
  },
  
  // Class Detail Routes
  {
    path: '',
    loadChildren: () => import('./pages/class-detail/class-detail.routes').then(m => m.classDetailRoutes)
  },
  
  // Default and fallback routes
  { path: '', redirectTo: '/class-list', pathMatch: 'full' },
  { path: '**', redirectTo: '/class-list' }
];
