import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-alert',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div *ngIf="show" class="alert-overlay">
      <div class="alert-container" [ngClass]="type">
        <div class="alert-header">
          <i>{{ icon }}</i>
          <h3>{{ title }}</h3>
          <button class="close-button" (click)="onClose()">
            <i>close</i>
          </button>
        </div>
        <div class="alert-content">
          <p>{{ message }}</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .alert-overlay {
      position: fixed;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      background-color: rgba(0, 0, 0, 0.5);
      display: flex;
      justify-content: center;
      align-items: flex-start;
      z-index: 1000;
      padding-top: 2rem;
    }

    .alert-container {
      background: white;
      border-radius: 8px;
      box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
      width: 90%;
      max-width: 500px;
      animation: slideDown 0.3s ease-out;
    }

    .alert-header {
      display: flex;
      align-items: center;
      padding: 1rem;
      border-bottom: 1px solid #eee;
    }

    .alert-header i {
      font-size: 1.5rem;
      margin-right: 0.5rem;
    }

    .alert-header h3 {
      margin: 0;
      flex-grow: 1;
    }

    .close-button {
      background: none;
      border: none;
      cursor: pointer;
      padding: 0.5rem;
      color: #666;
    }

    .close-button:hover {
      color: #333;
    }

    .alert-content {
      padding: 1rem;
    }

    .alert-content p {
      margin: 0;
      line-height: 1.5;
    }

    .error {
      border-top: 4px solid #dc3545;
    }

    .error i {
      color: #dc3545;
    }

    .success {
      border-top: 4px solid #28a745;
    }

    .success i {
      color: #28a745;
    }

    .warning {
      border-top: 4px solid #ffc107;
    }

    .warning i {
      color: #ffc107;
    }

    .info {
      border-top: 4px solid #17a2b8;
    }

    .info i {
      color: #17a2b8;
    }

    @keyframes slideDown {
      from {
        transform: translateY(-100%);
        opacity: 0;
      }
      to {
        transform: translateY(0);
        opacity: 1;
      }
    }
  `]
})
export class AlertComponent {
  @Input() show: boolean = false;
  @Input() type: 'error' | 'success' | 'warning' | 'info' = 'info';
  @Input() title: string = '';
  @Input() message: string = '';
  @Output() close = new EventEmitter<void>();

  get icon(): string {
    switch (this.type) {
      case 'error':
        return 'error';
      case 'success':
        return 'check_circle';
      case 'warning':
        return 'warning';
      case 'info':
        return 'info';
      default:
        return 'info';
    }
  }

  onClose() {
    this.close.emit();
  }
} 