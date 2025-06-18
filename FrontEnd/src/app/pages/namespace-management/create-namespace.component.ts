import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';
import { NamespaceService } from '../../../backend/services/namespace/namespace.service';

@Component({
  selector: 'app-create-namespace',
  standalone: true,
  imports: [CommonModule, RouterModule, InputComponent, ButtonComponent, AlertComponent],
  template: `
    <div class="container">
      <div class="header">
        <h2 class="large-text">Create Namespace</h2>
        <p class="medium-text">Add a new namespace to organize your code</p>
      </div>
      
      <div class="form-container">
        <!-- Namespace Name Input -->
        <app-input 
          label="Namespace Name"
          type="text"
          [value]="namespaceData.name"
          [error]="errors.name"
          (valueChange)="onNamespaceNameChange($event)">
        </app-input>

        <!-- Parent Namespace Input -->
        <app-input 
          label="Parent Namespace (Optional)"
          type="text"
          [value]="namespaceData.parentName"
          [error]="errors.parentName"
          placeholder="Enter parent namespace name"
          (valueChange)="onParentNamespaceChange($event)">
        </app-input>

        <!-- Action Buttons -->
        <div class="actions">
          <app-button 
            text="Create Namespace"
            className="primary"
            [onClick]="createNamespace"
            [disabled]="isLoading">
            <i>create_new_folder</i>
          </app-button>
          
          <app-button 
            text="Cancel"
            className="secondary"
            [onClick]="navigateBack"
            [disabled]="isLoading">
            <i>close</i>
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
    name: '',
    parentName: ''
  };
  
  errors = {
    name: null as string | null,
    parentName: null as string | null
  };

  message: string = '';
  messageType: 'success' | 'error' = 'success';
  isLoading: boolean = false;

  constructor(
    private router: Router,
    private namespaceService: NamespaceService
  ) {}

  ngOnInit() {}

  onNamespaceNameChange(value: string) {
    this.namespaceData.name = value;
    this.clearError('name');
  }

  onParentNamespaceChange(value: string) {
    this.namespaceData.parentName = value;
    this.clearError('parentName');
  }

  createNamespace = () => {
    if (this.validateForm()) {
      this.isLoading = true;
      this.message = '';

      const requestBody = {
        namespaceName: this.namespaceData.name.trim(),
        parentNamespaceName: this.namespaceData.parentName?.trim() || null
      };

      console.log('Request body for Create Namespace:', requestBody);

      this.namespaceService.createNamespace(requestBody).subscribe({
        next: () => {
          this.isLoading = false;
          this.showMessage('Namespace created successfully!', 'success');
          setTimeout(() => {
            this.router.navigate(['/class-list']);
          }, 1500);
        },
        error: (error) => {
          this.isLoading = false;
          this.showMessage(error.error?.message || 'An error occurred while creating the namespace', 'error');
          console.error('Error creating namespace:', error);
        }
      });
    }
  }

  navigateBack = () => {
    this.router.navigate(['/class-list']);
  }

  private validateForm(): boolean {
    this.clearAllErrors();
    let isValid = true;

    if (!this.namespaceData.name || this.namespaceData.name.trim().length === 0) {
      this.errors.name = 'Namespace name is required';
      isValid = false;
    }

    return isValid;
  }

  private clearError(field: keyof typeof this.errors) {
    this.errors[field] = null;
  }

  private clearAllErrors() {
    this.errors = {
      name: null,
      parentName: null
    };
  }

  private showMessage(text: string, type: 'success' | 'error') {
    this.message = text;
    this.messageType = type;
  }
} 