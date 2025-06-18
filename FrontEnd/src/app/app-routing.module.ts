import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ClassDetailComponent } from './pages/class-detail/class-detail.component';

const routes: Routes = [
  // ... existing code ...
  { path: 'classes/:id', component: ClassDetailComponent },
  // ... existing code ...
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { } 