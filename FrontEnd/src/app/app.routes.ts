import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { CreateClassComponent } from './components/create-class/create-class.component';
import { ClassListComponent } from './components/class-list/class-list.component';
import { AddAttributeComponent } from './components/add-attribute/add-attribute.component';
import { AddMethodComponent } from './components/add-method/add-method.component';
import { ClassDetailComponent } from './pages/class-detail/class-detail.component';
import { authGuard } from './guards/auth.guard';
import { ExecuteMethodComponent } from './components/execute-method/execute-method.component';
import { CreateNamespaceComponent } from './components/create-namespace/create-namespace.component';
import { CreateInterfaceComponent } from './components/create-interface/create-interface.component';
import { ImplementInterfaceComponent } from './components/implement-interface/implement-interface.component';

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
