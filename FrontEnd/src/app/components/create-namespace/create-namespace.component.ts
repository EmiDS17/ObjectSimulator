import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { NamespaceService } from '../../../backend/services/namespace/namespace.service';
import { Router } from '@angular/router';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';

@Component({
  selector: 'app-create-namespace',
  standalone: true,
  imports: [CommonModule, InputComponent, ButtonComponent, AlertComponent],
  template: `
      <div class="container">
        <div class="header">
          <h2 class="large-text">Create New Namespace</h2>
          <p class="medium-text">Fill out the form below to create a new namespace definition</p>
        </div>
        
        <div class="form-container">
          <!-- Namespace Name Input -->
          <app-input 
            label="Namespace Name"
            type="text"
            [value]="namespaceData.namespaceName"
            [error]="errors.namespaceName"
            (valueChange)="onNameChange($event)">
          </app-input>

          <!-- Parent Namespace Input -->
          <app-input 
            label="Parent Namespace"
            type="text"
            [value]="namespaceData.parentNamespaceName"
            [error]="errors.parentNamespaceName"
            placeholder="Enter parent namespace name (optional)"
            (valueChange)="onParentNamespaceChange($event)">
          </app-input>

          <!-- Action Buttons -->
          <div class="actions">
            <app-button 
              text="Save Namespace"
              className="primary"
              [onClick]="saveNamespace"
              [disabled]="isLoading">
              <i>save</i>
            </app-button>
            
            <app-button 
              text="Clear Form"
              className="secondary"
              [onClick]="clearForm"
              [disabled]="isLoading">
              <i>clear</i>
            </app-button>
          </div>
        </div>
      </div>

      <!-- Alert Component -->
      <app-alert
        [show]="!!message"
        [type]="messageType"
        [title]="messageType === 'success' ? 'Success' : 'Error'"
        [message]="message"
        (close)="message = ''">
      </app-alert>
  `,
  styleUrls: ['./create-namespace.component.css']
})
export class CreateNamespaceComponent implements OnInit {
  namespaceData = {
    namespaceName: '',
    parentNamespaceName: ''
  };
  
  errors = {
    namespaceName: null as string | null,
    parentNamespaceName: null as string | null
  };

  message: string = '';
  messageType: 'success' | 'error' = 'success';
  isLoading: boolean = false;

  constructor(
    private namespaceService: NamespaceService,
    private router: Router
  ) {}

  ngOnInit() {
    console.log('CreateNamespaceComponent loaded');
  }

  onNameChange(value: string) {
    this.namespaceData.namespaceName = value;
    this.clearError('namespaceName');
  }

  onParentNamespaceChange(value: string) {
    this.namespaceData.parentNamespaceName = value || '';
    this.clearError('parentNamespaceName');
  }

  saveNamespace = () => {
    if (this.validateForm()) {
      this.isLoading = true;
      this.message = '';

      const namespaceData = {
        namespaceName: this.namespaceData.namespaceName,
        parentNamespaceName: this.namespaceData.parentNamespaceName || ''
      };

      this.namespaceService.createNamespace(namespaceData).subscribe({
        next: () => {
          this.showMessage('Namespace created successfully!', 'success');
          setTimeout(() => {
            this.router.navigate(['/class-list']);
          }, 1500);
        },
        error: (error) => {
          this.showMessage(error.error.message, 'error');
          console.error('Error creating namespace:', error);
        },
        complete: () => {
          this.isLoading = false;
        }
      });
    }
  }

  clearForm = () => {
    this.clearFormData();
    this.clearAllErrors();
    this.message = '';
  }

  private validateForm(): boolean {
    this.clearAllErrors();
    let isValid = true;

    if (!this.namespaceData.namespaceName || this.namespaceData.namespaceName.trim().length === 0) {
      this.errors.namespaceName = 'Namespace name is required';
      isValid = false;
    } else if (this.namespaceData.namespaceName.trim().length < 2) {
      this.errors.namespaceName = 'Namespace name must be at least 2 characters';
      isValid = false;
    }

    return isValid;
  }

  private clearFormData() {
    this.namespaceData = {
      namespaceName: '',
      parentNamespaceName: ''
    };
  }

  private clearError(field: keyof typeof this.errors) {
    this.errors[field] = null;
  }

  private clearAllErrors() {
    this.errors = {
      namespaceName: null,
      parentNamespaceName: null
    };
  }

  private showMessage(text: string, type: 'success' | 'error') {
    this.message = text;
    this.messageType = type;
  }
} 