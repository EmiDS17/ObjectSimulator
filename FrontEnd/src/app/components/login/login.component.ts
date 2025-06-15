import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, CommonModule],
  template: `
    <div class="login-container">
      <div class="login-box">
        <h2 class="large">Login</h2>
        <form (ngSubmit)="onSubmit()">
          <div class="field border">
            <label for="apiKey">API Key</label>
            <input
              type="password"
              id="apiKey"
              name="apiKey"
              [(ngModel)]="apiKey"
              required
              placeholder="Enter your API key"
            />
          </div>
          <button class="primary" type="submit" [disabled]="!apiKey">
            <i>login</i>
            <span>Login</span>
          </button>
          <div *ngIf="errorMessage" class="error-message">
            {{ errorMessage }}
          </div>
        </form>
      </div>
    </div>
  `,
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  apiKey: string = '';
  errorMessage: string = '';

  constructor(private router: Router) {}

  onSubmit() {
    if (this.apiKey) {
      // Store the API key in localStorage
      localStorage.setItem('apiKey', this.apiKey);
      // Navigate to the main page
      this.router.navigate(['/class-list']);
    } else {
      this.errorMessage = 'Please enter your API key';
    }
  }
} 