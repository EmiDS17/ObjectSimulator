import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { DropdownComponent } from '../../Oldcomponents/dropdown/dropdown.component';
import { CheckboxComponent } from '../../Oldcomponents/checkbox/checkbox.component';
import { AttributeService } from '../../../backend/services/attribute/attribute.service';
import { ClassService } from '../../../backend/services/class/class.service';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';
import { ACCESS_TYPE_MAP, ACCESS_TYPE_OPTIONS, getAccessTypeText, getAccessTypeNumber, isValidAccessType } from '../../utils/access-type.util';

@Component({
  selector: 'app-add-attribute',
  standalone: true,
  imports: [CommonModule, RouterModule, InputComponent, ButtonComponent, DropdownComponent, CheckboxComponent, AlertComponent],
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

        <!-- Reference Type Input -->
        <app-input 
          label="Reference Type"
          type="text"
          [value]="attributeData.referenceType"
          [error]="errors.referenceType"
          placeholder="e.g., string, int, MyClass"
          (valueChange)="onReferenceTypeChange($event)">
        </app-input>

        <!-- Instance Type Input -->
        <app-input 
          label="Instance Type"
          type="text"
          [value]="attributeData.instanceType"
          [error]="errors.instanceType"
          placeholder="e.g., string, int, MyClass"
          (valueChange)="onInstanceTypeChange($event)">
        </app-input>

        <!-- Access Type Dropdown -->
        <app-dropdown
          label="Access Type"
          [options]="accessTypeOptions"
          [value]="getAccessTypeText(attributeData.accessType)"
          [error]="errors.accessType"
          (valueChange)="onAccessTypeChange($event)">
        </app-dropdown>

        <!-- Static Checkbox -->
        <app-checkbox 
          label="Static Attribute"
          [value]="attributeData.isStatic"
          (valueChange)="onStaticChange($event)">
        </app-checkbox>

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
    isStatic: false,
    accessType: 1, // Default to public (1)
    referenceType: '',
    instanceType: ''
  };
  
  accessTypeOptions = ACCESS_TYPE_OPTIONS;
  accessTypeMap = ACCESS_TYPE_MAP;
  
  errors = {
    name: null as string | null,
    referenceType: null as string | null,
    instanceType: null as string | null,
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

  onReferenceTypeChange(value: string) {
    this.attributeData.referenceType = value;
    this.clearError('referenceType');
  }

  onInstanceTypeChange(value: string) {
    this.attributeData.instanceType = value;
    this.clearError('instanceType');
  }

  onAccessTypeChange(value: string) {
    this.attributeData.accessType = this.accessTypeMap[value as keyof typeof this.accessTypeMap];
    this.clearError('accessType');
  }

  onStaticChange(value: boolean) {
    this.attributeData.isStatic = value;
  }

  getAccessTypeText(value: number): string {
    return getAccessTypeText(value);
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
          this.isLoading = false;
          this.showMessage('Attribute created successfully!', 'success');
          setTimeout(() => {
            this.router.navigate(['/class-list']);
          }, 1500);
        },
        error: (error) => {
          this.isLoading = false;
          this.showMessage(error.error?.message || 'An error occurred while creating the attribute', 'error');
          console.error('Error creating attribute:', error);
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

    if (!this.attributeData.referenceType || this.attributeData.referenceType.trim().length === 0) {
      this.errors.referenceType = 'Reference type is required';
      isValid = false;
    }

    if (!this.attributeData.instanceType || this.attributeData.instanceType.trim().length === 0) {
      this.errors.instanceType = 'Instance type is required';
      isValid = false;
    }

    if (!isValidAccessType(this.attributeData.accessType)) {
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
      referenceType: null,
      instanceType: null,
      accessType: null
    };
  }

  private showMessage(text: string, type: 'success' | 'error') {
    this.message = text;
    this.messageType = type;
  }
} 