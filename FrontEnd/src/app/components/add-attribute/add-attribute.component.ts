import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { DropdownComponent } from '../../Oldcomponents/dropdown/dropdown.component';
import { AttributeService } from '../../../backend/services/class/attribute.service';
import { ClassService } from '../../../backend/services/class/class.service';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';

@Component({
  selector: 'app-add-attribute',
  standalone: true,
  imports: [CommonModule, RouterModule, InputComponent, ButtonComponent, DropdownComponent, AlertComponent],
  template: `
    <div class="container">
      <div class="header">
        <h2 class="large-text">Add Attribute</h2>
        <p class="medium-text">Add a new attribute to {{ className }}</p>
      </div>

      <div class="form-container">
        <!-- Attribute Name Input -->
        <app-input 
          label="Attribute Name"
          type="text"
          [value]="attributeData.name"
          [error]="errors.name"
          (valueChange)="onNameChange($event)">
        </app-input>

        <!-- Simulated Type Input -->
        <app-input 
          label="Simulated Type"
          type="text"
          [value]="attributeData.simulatedType"
          [error]="errors.simulatedType"
          (valueChange)="onSimulatedTypeChange($event)">
        </app-input>

        <!-- Access Type Dropdown -->
        <app-dropdown
          label="Access Type"
          [options]="accessTypeOptions"
          [value]="getAccessTypeText(attributeData.accessType)"
          [error]="errors.accessType"
          (valueChange)="onAccessTypeChange($event)">
        </app-dropdown>

        <!-- Action Buttons -->
        <div class="actions">
          <app-button 
            text="Save Attribute"
            className="primary"
            [onClick]="saveAttribute"
            [disabled]="isLoading">
            <i>save</i>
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
  styleUrls: ['./add-attribute.component.css']
})
export class AddAttributeComponent implements OnInit {
  className: string = '';
  classId: number = 0;
  attributeData = {
    id: 0,
    name: '',
    simulatedType: '',
    accessType: 1 // Default to public
  };
  
  accessTypeOptions = ['public', 'private', 'protected'];
  accessTypeMap = {
    'public': 1,
    'private': 2,
    'protected': 3
  };
  
  errors = {
    name: null as string | null,
    simulatedType: null as string | null,
    accessType: null as string | null
  };

  message: string = '';
  messageType: 'success' | 'error' = 'success';
  isLoading: boolean = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private attributeService: AttributeService,
    private classService: ClassService
  ) {}

  ngOnInit() {
    const id = this.route.snapshot.url[1]?.path;
    console.log('Raw ID from URL:', id);
    
    if (!id) {
      console.log('ID is missing');
      this.showMessage('Class ID is required', 'error');
      setTimeout(() => {
        this.router.navigate(['/class-list']);
      }, 1500);
      return;
    }

    const numericId = parseInt(id, 10);
    console.log('Parsed numeric ID:', numericId);
    
    if (!isNaN(numericId)) {
      this.classId = numericId;
      console.log('Final classId:', this.classId);
    } else {
      console.log('Invalid numeric ID');
      this.showMessage('Invalid class ID format', 'error');
      setTimeout(() => {
        this.router.navigate(['/class-list']);
      }, 1500);
    }
  }

  onNameChange(value: string) {
    this.attributeData.name = value;
    this.clearError('name');
  }

  onSimulatedTypeChange(value: string) {
    this.attributeData.simulatedType = value;
    this.clearError('simulatedType');
  }

  onAccessTypeChange(value: string) {
    this.attributeData.accessType = this.accessTypeMap[value as keyof typeof this.accessTypeMap];
    this.clearError('accessType');
  }

  getAccessTypeText(value: number): string {
    return Object.entries(this.accessTypeMap).find(([_, v]) => v === value)?.[0] || 'public';
  }

  saveAttribute = () => {
    if (this.validateForm()) {
      this.isLoading = true;
      this.message = '';

      const attributeData = {
        ...this.attributeData,
      };   
      console.log(attributeData);
      console.log(this.classId);

      this.attributeService.createAttribute(attributeData, this.classId).subscribe({
        next: () => {
          this.showMessage('Attribute created successfully!', 'success');
          setTimeout(() => {
            this.router.navigate(['/class-list']);
          }, 1500);
        },
        error: (error) => {
          this.showMessage(error.error.message, 'error');
          console.error('Error creating attribute:', error);
          this.isLoading = false;
        },
        complete: () => {
          this.isLoading = false;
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

    if (!this.attributeData.name || this.attributeData.name.trim().length === 0) {
      this.errors.name = 'Attribute name is required';
      isValid = false;
    }

    if (!this.attributeData.simulatedType || this.attributeData.simulatedType.trim().length === 0) {
      this.errors.simulatedType = 'Simulated type is required';
      isValid = false;
    }

    if (!this.attributeData.accessType || this.attributeData.accessType < 1 || this.attributeData.accessType > 3) {
      this.errors.accessType = 'Access type must be public, private, or protected';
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
      simulatedType: null,
      accessType: null
    };
  }

  private showMessage(text: string, type: 'success' | 'error') {
    this.message = text;
    this.messageType = type;
  }
} 