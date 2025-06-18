import { Component, Input, Output, EventEmitter, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-modal',
  standalone: true,
  imports: [CommonModule],
  template: `
    <!-- Overlay -->
    <div 
      *ngIf="isOpen && showOverlay" 
      class="overlay active"
      (click)="onOverlayClick()">
    </div>

    <!-- Modal Dialog -->
    <div 
      *ngIf="isOpen"
      [class]="dialogClasses"
      (click)="onBackdropClick($event)">
      
      <!-- Modal Header -->
      <header *ngIf="title" class="modal-header">
        <h5 class="modal-title">{{ title }}</h5>
        <button 
          *ngIf="showCloseButton"
          class="transparent circle small" 
          (click)="close()">
          <i>close</i>
        </button>
      </header>

      <!-- Modal Content -->
      <main class="modal-content">
        <ng-content></ng-content>
      </main>

      <!-- Modal Footer -->
      <footer *ngIf="showFooter" class="modal-footer">
        <ng-content select="[slot=footer]"></ng-content>
      </footer>
    </div>
  `,
  styles: [`
    .overlay {
      position: fixed;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      background: rgba(0, 0, 0, 0.5);
      z-index: 999;
      backdrop-filter: blur(2px);
    }

    .dialog {
      position: fixed;
      top: 50%;
      left: 50%;
      transform: translate(-50%, -50%);
      z-index: 1000;
      background: var(--surface, #fdf8fd);
      color: var(--on-surface, #1c1b1e);
      border: none;
      border-radius: 12px;
      box-shadow: 0 8px 32px rgba(0, 0, 0, 0.24);
      max-height: 90vh;
      max-width: 90vw;
      min-width: 320px;
      display: flex;
      flex-direction: column;
      overflow: hidden;
      animation: modalSlideIn 0.3s cubic-bezier(0.25, 0.8, 0.25, 1);
    }

    .dialog.large {
      width: 80vw;
      height: 80vh;
    }

    .dialog.medium {
      width: 60vw;
      height: 60vh;
    }

    .dialog.small {
      width: 40vw;
      height: auto;
      max-height: 60vh;
    }

    .dialog.fullscreen {
      width: 100vw;
      height: 100vh;
      max-width: 100vw;
      max-height: 100vh;
      border-radius: 0;
      top: 0;
      left: 0;
      transform: none;
    }

    .modal-header {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 24px 24px 16px 24px;
      border-bottom: 1px solid var(--outline-variant, #cac4cf);
      flex-shrink: 0;
    }

    .modal-title {
      margin: 0;
      font-weight: 500;
      font-size: 1.25rem;
      color: var(--on-surface, #1c1b1e);
    }

    .modal-content {
      flex: 1;
      padding: 24px;
      overflow-y: auto;
      overflow-x: hidden;
      min-height: 0;
    }

    .modal-footer {
      padding: 16px 24px 24px 24px;
      border-top: 1px solid var(--outline-variant, #cac4cf);
      display: flex;
      gap: 12px;
      justify-content: flex-end;
      align-items: center;
      flex-shrink: 0;
    }

    @keyframes modalSlideIn {
      0% {
        opacity: 0;
        transform: translate(-50%, -50%) scale(0.9) translateY(-20px);
      }
      100% {
        opacity: 1;
        transform: translate(-50%, -50%) scale(1) translateY(0);
      }
    }

    @media (max-width: 768px) {
      .dialog.large,
      .dialog.medium {
        width: 95vw;
        height: 85vh;
        margin: 0;
      }
      
      .dialog.small {
        width: 90vw;
        max-height: 70vh;
      }

      .modal-header,
      .modal-content,
      .modal-footer {
        padding-left: 16px;
        padding-right: 16px;
      }

      .modal-header {
        padding-top: 20px;
        padding-bottom: 12px;
      }

      .modal-content {
        padding-top: 20px;
        padding-bottom: 20px;
      }

      .modal-footer {
        padding-top: 12px;
        padding-bottom: 20px;
      }
    }

    @media (max-width: 480px) {
      .dialog {
        min-width: 280px;
      }
      
      .modal-footer {
        flex-direction: column;
        gap: 8px;
      }
      
      .modal-footer > * {
        width: 100%;
      }
    }
  `]
})
export class ModalComponent implements OnInit, OnDestroy {
  @Input() isOpen: boolean = false;
  @Input() title: string = '';
  @Input() size: 'small' | 'medium' | 'large' | 'fullscreen' = 'medium';
  @Input() showCloseButton: boolean = true;
  @Input() showFooter: boolean = false;
  @Input() showOverlay: boolean = true;
  @Input() closeOnBackdropClick: boolean = true;
  @Input() closeOnEscape: boolean = true;

  @Output() modalClose = new EventEmitter<void>();
  @Output() modalOpen = new EventEmitter<void>();

  get dialogClasses(): string {
    return `dialog ${this.size}`;
  }

  ngOnInit() {
    if (this.closeOnEscape) {
      document.addEventListener('keydown', this.handleEscapeKey);
    }
  }

  ngOnDestroy() {
    if (this.closeOnEscape) {
      document.removeEventListener('keydown', this.handleEscapeKey);
    }
    // Restore body scroll when component is destroyed
    document.body.style.overflow = '';
  }

  private handleEscapeKey = (event: KeyboardEvent) => {
    if (event.key === 'Escape' && this.isOpen) {
      this.close();
    }
  }

  onBackdropClick(event: MouseEvent) {
    if (this.closeOnBackdropClick && event.target === event.currentTarget) {
      this.close();
    }
  }

  onOverlayClick() {
    if (this.closeOnBackdropClick) {
      this.close();
    }
  }

  open() {
    this.isOpen = true;
    this.modalOpen.emit();
    // Prevent body scroll when modal is open
    document.body.style.overflow = 'hidden';
  }

  close() {
    this.isOpen = false;
    this.modalClose.emit();
    // Restore body scroll
    document.body.style.overflow = '';
  }
} 