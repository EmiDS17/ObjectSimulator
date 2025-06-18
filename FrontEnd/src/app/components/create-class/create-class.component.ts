import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { CheckboxComponent } from '../../Oldcomponents/checkbox/checkbox.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { ClassService } from '../../../backend/services/class/class.service';
import { Router } from '@angular/router';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';

@Component({
  selector: 'app-create-class',
  standalone: true,
  imports: [CommonModule, InputComponent, CheckboxComponent, ButtonComponent, AlertComponent],
  template: `
      <div class="container">
        <div class="header">
          <h2 class="large-text">Create New Class</h2>
          <p class="medium-text">Fill out the form below to create a new class definition</p>
        </div>
        
        <div class="form-container">
          <!-- Class Name Input -->
          <app-input 
            label="Class Name"
            type="text"
            [value]="classData.name"
            [error]="errors.name"
            (valueChange)="onNameChange($event)">
          </app-input>

          <!-- Namespace Name Input -->
          <app-input 
            label="Namespace Name"
            type="text"
            [value]="classData.namespaceName"
            [error]="errors.namespaceName"
            placeholder="Enter namespace name"
            (valueChange)="onNamespaceNameChange($event)">
          </app-input>

          <!-- Abstract Checkbox -->
          <app-checkbox 
            label="Abstract Class"
            [value]="classData.isAbstract"
            (valueChange)="onAbstractChange($event)">
          </app-checkbox>

          <!-- Sealed Checkbox -->
          <app-checkbox 
            label="Sealed Class"
            [value]="classData.isSealed"
            (valueChange)="onSealedChange($event)">
          </app-checkbox>

          <!-- Father Class Input -->
          <app-input 
            label="Father Class"
            type="text"
            [value]="classData.fatherClass"
            [error]="errors.fatherClass"
            placeholder="Enter father class name (optional)"
            (valueChange)="onFatherClassChange($event)">
          </app-input>

          <!-- Action Buttons -->
          <div class="actions">
            <app-button 
              text="Save Class"
              className="primary"
              [onClick]="saveClass"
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
  styleUrls: ['./create-class.component.css']
})
export class CreateClassComponent implements OnInit {
  classData = {
    name: '',
    namespaceName: '',
    isAbstract: false,
    isSealed: false,
    fatherClass: null as string | null
  };
  
  errors = {
    name: null as string | null,
    namespaceName: null as string | null,
    fatherClass: null as string | null
  };

  message: string = '';
  messageType: 'success' | 'error' = 'success';
  isLoading: boolean = false;

  constructor(
    private classService: ClassService,
    private router: Router
  ) {}

  ngOnInit() {
    console.log('CreateClassComponent loaded');
  }

  onNameChange(value: string) {
    this.classData.name = value;
    this.clearError('name');
  }

  onNamespaceNameChange(value: string) {
    this.classData.namespaceName = value;
    this.clearError('namespaceName');
  }

  onAbstractChange(value: boolean) {
    this.classData.isAbstract = value;
  }

  onSealedChange(value: boolean) {
    this.classData.isSealed = value;
  }

  onFatherClassChange(value: string) {
    this.classData.fatherClass = value || null;
    this.clearError('fatherClass');
  }

  saveClass = () => {
    if (this.validateForm()) {
      this.isLoading = true;
      this.message = '';

      // Create baseClass object if provided
      const baseClass = this.classData.fatherClass?.trim() 
        ? {
            id: 0,
            name: this.classData.fatherClass.trim(),
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            namespace: {
              id: 0,
              name: '',
              parent: null
            },
            attributes: [],
            methods: []
          }
        : null;

      const classData = {
        id: 0,
        name: this.classData.name,
        isAbstract: this.classData.isAbstract,
        isSealed: this.classData.isSealed,

        baseClass: this.classData.fatherClass?.trim() 
          ? {
              id: 0,
              name: this.classData.fatherClass.trim(),
              isAbstract: false,
              isSealed: false,
              baseClass: null,
              namespace: {
                id: 0,
                name: '',
                parent: null
              },
              attributes: [],
              methods: []
            }
          : null,
        namespace: {
          id: 0,
          name: this.classData.namespaceName,
          parent: null
        },

        Interfaces: [],
        attributes: [],
        methods: []
      };

      console.log('Request being sent to backend:', JSON.stringify(classData, null, 2));

      this.classService.createClass(classData).subscribe({
        next: () => {
          this.isLoading = false;
          this.showMessage('Class created successfully!', 'success');
          setTimeout(() => {
            this.router.navigate(['/class-list']);
          }, 1500);
        },
        error: (error) => {
          this.isLoading = false;
          this.showMessage(error.error?.message || 'An error occurred while creating the class', 'error');
          console.error('Error creating class:', error);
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

    if (!this.classData.name || this.classData.name.trim().length === 0) {
      this.errors.name = 'Class name is required';
      isValid = false;
    } else if (this.classData.name.trim().length < 2) {
      this.errors.name = 'Class name must be at least 2 characters';
      isValid = false;
    }

    if (!this.classData.namespaceName || this.classData.namespaceName.trim().length === 0) {
      this.errors.namespaceName = 'Namespace name is required';
      isValid = false;
    } else if (this.classData.namespaceName.trim().length < 2) {
      this.errors.namespaceName = 'Namespace name must be at least 2 characters';
      isValid = false;
    }

    return isValid;
  }

  private clearFormData() {
    this.classData = {
      name: '',
      namespaceName: '',
      isAbstract: false,
      isSealed: false,
      fatherClass: null
    };
  }

  private clearError(field: keyof typeof this.errors) {
    this.errors[field] = null;
  }

  private clearAllErrors() {
    this.errors = {
      name: null,
      namespaceName: null,
      fatherClass: null
    };
  }

  private showMessage(text: string, type: 'success' | 'error') {
    this.message = text;
    this.messageType = type;
  }
} 