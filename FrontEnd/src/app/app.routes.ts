import { Routes } from '@angular/router';
import { LoginComponent } from './pages/auth/login.component';
import { CreateClassComponent } from './pages/class-management/create-class.component';
import { ClassListComponent } from './pages/class-management/class-list.component';
import { AddAttributeComponent } from './pages/class-management/add-attribute.component';
import { AddMethodComponent } from './pages/class-management/add-method.component';
import { ClassDetailComponent } from './pages/class-detail/class-detail.component';
import { authGuard } from './guards/auth.guard';
import { ExecuteMethodComponent } from './pages/execution/execute-method.component';
import { CreateNamespaceComponent } from './pages/namespace-management/create-namespace.component';
import { CreateInterfaceComponent } from './pages/interface-management/create-interface.component';
import { ImplementInterfaceComponent } from './pages/class-management/implement-interface.component';
import { InterfaceListComponent } from './pages/interface-management/interface-list.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { 
    path: 'create-class', 
    component: CreateClassComponent, 
    canActivate: [] 
  },
  { 
    path: 'class-list', 
    component: ClassListComponent, 
    canActivate: [] 
  },
  { 
    path: 'interface-list', 
    component: InterfaceListComponent, 
    canActivate: [] 
  },
  { 
    path: 'classes/:id', 
    component: ClassDetailComponent, 
    canActivate: [] 
  },
  { 
    path: 'add-attribute/:className', 
    component: AddAttributeComponent, 
    canActivate: [] 
  },
  { 
    path: 'add-method/:className', 
    component: AddMethodComponent, 
    canActivate: [] 
  },
  {
    path: 'execute-method',
    component: ExecuteMethodComponent
  },
  {
    path: 'execute-method/:id',
    component: ExecuteMethodComponent
  },
  { 
    path: 'create-namespace', 
    component: CreateNamespaceComponent, 
    canActivate: [] 
  },
  { 
    path: 'create-interface', 
    component: CreateInterfaceComponent, 
    canActivate: [] 
  },
  { 
    path: 'implement-interface/:className', 
    component: ImplementInterfaceComponent, 
    canActivate: [] 
  },
  { path: '', redirectTo: '/class-list', pathMatch: 'full' },
  { path: '**', redirectTo: '/class-list' }
];
