import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-nav-bar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <nav class="navbar">
      <div class="nav-brand">
        <a routerLink="/class-list">Object Simulator</a>
      </div>
      <div class="nav-links">
        <a routerLink="/class-list" routerLinkActive="active" [routerLinkActiveOptions]="{exact: true}">
          <i>list</i>
          Class List
        </a>
        <a routerLink="/interface-list" routerLinkActive="active">
          <i>list_alt</i>
          Interface List
        </a>
        <a routerLink="/create-class" routerLinkActive="active">
          <i>add_circle</i>
          Create Class
        </a>
        <a routerLink="/create-namespace" routerLinkActive="active">
          <i>create_new_folder</i>
          Create Namespace
        </a>
        <a routerLink="/create-interface" routerLinkActive="active">
          <i>integration_instructions</i>
          Create Interface
        </a>
        <a routerLink="/execute-method" routerLinkActive="active">
          <i>play_arrow</i>
          Execute Method
        </a>
      </div>
    </nav>
  `,
  styleUrls: ['./nav-bar.component.css']
})
export class NavBarComponent {
  constructor(private router: Router) {}

  logout() {
    localStorage.removeItem('apiKey');
    this.router.navigate(['/login']);
  }
} 