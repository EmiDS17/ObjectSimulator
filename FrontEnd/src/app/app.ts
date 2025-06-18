import { Component, OnInit } from '@angular/core';
import { Router, RouterOutlet, NavigationEnd } from '@angular/router';
import { CommonModule } from '@angular/common';
import { NavBarComponent } from './components/nav-bar/nav-bar.component';
import { filter } from 'rxjs/operators';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, CommonModule, NavBarComponent],
  template: `
    <div class="app-container">
      <app-nav-bar *ngIf="!isLoginPage"></app-nav-bar>
      <main [class.with-navbar]="!isLoginPage">
        <router-outlet></router-outlet>
      </main>
    </div>
  `,
  styles: [`
    .app-container {
      min-height: 100vh;
      display: flex;
      flex-direction: column;
    }
    
    main {
      flex: 1;
      min-height: calc(100vh - 64px);
    }
    
    main.with-navbar {
      margin-top: 0;
    }
  `]
})
export class AppComponent implements OnInit {
  title = 'frontend';
  isLoginPage = false;

  constructor(private router: Router, private http: HttpClient) {}

  ngOnInit() {
    // Initialize the current route check
    this.checkCurrentRoute();
    
    // Listen for route changes
    this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe((event: NavigationEnd) => {
        this.isLoginPage = event.url === '/login';
        console.log('Current route:', event.url, 'Is login page:', this.isLoginPage);
      });
  }

  private checkCurrentRoute() {
    this.isLoginPage = this.router.url === '/login';
    console.log('Initial route:', this.router.url, 'Is login page:', this.isLoginPage);
  }
}
