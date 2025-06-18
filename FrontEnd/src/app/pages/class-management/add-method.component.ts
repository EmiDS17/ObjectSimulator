import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { CheckboxComponent } from '../../Oldcomponents/checkbox/checkbox.component';
import { DropdownComponent } from '../../Oldcomponents/dropdown/dropdown.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';
import { ClassService } from '../../../backend/services/class/class.service';
import { 
  MethodCreateModel, 
  MethodParameterModel, 
  MethodLocalVariableModel, 
  InnerMethodCallModel,
  ParameterInstanceModel
} from '../../../backend/services/class/models/method-create-model';

@Component({
  selector: 'app-add-method',
  standalone: true,
  imports: [CommonModule, RouterModule, InputComponent, CheckboxComponent, DropdownComponent, ButtonComponent, AlertComponent],
  template: `
    <div class="container">
      <div class="header">
        <h2 class="large-text">Add Method</h2>
        <p class="medium-text">Add a new method to your class</p>
      </div>
      
      <div class="form-container">
        <!-- Method Basic Info -->
        <div class="method-basic-info">
          <app-input 
            label="Method Name"
            type="text"
            [value]="methodData.methodName"
            [error]="errors.methodName"
            (valueChange)="onMethodNameChange($event)">
          </app-input>

          <app-input 
            label="Return Type"
            type="text"
            [value]="methodData.returnTypeName"
            [error]="errors.returnTypeName"
            placeholder="e.g., void, string, int"
            (valueChange)="onMethodReturnTypeChange($event)">
          </app-input>

          <app-dropdown 
            label="Access Type"
            [options]="accessTypeOptions"
            [value]="methodData.accessTypeName"
            [error]="errors.accessTypeName"
            (valueChange)="onMethodAccessTypeChange($event)">
          </app-dropdown>
        </div>

        <!-- Method Modifiers -->
        <div class="method-modifiers">
          <h4>Method Modifiers</h4>
          <div class="checkbox-grid">
            <app-checkbox 
              label="Abstract"
              [value]="methodData.isAbstract"
              (valueChange)="onMethodModifierChange('isAbstract', $event)">
            </app-checkbox>

            <app-checkbox 
              label="Sealed"
              [value]="methodData.isSealed"
              (valueChange)="onMethodModifierChange('isSealed', $event)">
            </app-checkbox>

            <app-checkbox 
              label="Static"
              [value]="methodData.isStatic"
              (valueChange)="onMethodModifierChange('isStatic', $event)">
            </app-checkbox>

            <app-checkbox 
              label="Virtual"
              [value]="methodData.isVirtual"
              (valueChange)="onMethodModifierChange('isVirtual', $event)">
            </app-checkbox>

            <app-checkbox 
              label="Override"
              [value]="methodData.isOverride"
              (valueChange)="onMethodModifierChange('isOverride', $event)">
            </app-checkbox>
          </div>
        </div>

        <!-- Action Buttons -->
        <div class="actions">
          <app-button 
            text="Add Method"
            className="primary"
            [onClick]="addMethod"
            [disabled]="isLoading">
            <i>add</i>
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
  styleUrls: ['./add-method.component.css']
})
export class AddMethodComponent implements OnInit {
  classId: number = 0;
  methodData: MethodCreateModel = {
    methodName: '',
    isAbstract: false,
    isSealed: false,
    isStatic: false,
    isVirtual: false,
    isOverride: false,
    returnTypeName: '',
    accessTypeName: 'public',
    parameters: [],
    localVariables: [],
    innerMethodCalls: []
  };
  
  accessTypeOptions = ['public', 'private', 'protected'];
  
  errors = {
    methodName: null as string | null,
    returnTypeName: null as string | null,
    accessTypeName: null as string | null
  };

  message: string = '';
  messageType: 'success' | 'error' = 'success';
  isLoading: boolean = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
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

  onMethodNameChange(value: string) {
    this.methodData.methodName = value;
    this.errors.methodName = null;
  }

  onMethodReturnTypeChange(value: string) {
    this.methodData.returnTypeName = value;
    this.errors.returnTypeName = null;
  }

  onMethodAccessTypeChange(value: string) {
    this.methodData.accessTypeName = value;
    this.errors.accessTypeName = null;
  }

  onMethodModifierChange(modifier: keyof MethodCreateModel, value: boolean) {
    (this.methodData as any)[modifier] = value;
  }

  addMethod = () => {
    if (this.validateForm()) {
      this.isLoading = true;
      this.message = '';

      this.classService.createMethod(this.classId, this.methodData).subscribe({
        next: () => {
          this.isLoading = false;
          this.showMessage('Method added successfully!', 'success');
          setTimeout(() => {
            this.router.navigate(['/class-list']);
          }, 1500);
        },
        error: (error: any) => {
          this.isLoading = false;
          this.showMessage(error.error?.message || 'An error occurred while adding the method', 'error');
          console.error('Error adding method:', error);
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

    if (!this.methodData.methodName || this.methodData.methodName.trim().length === 0) {
      this.errors.methodName = 'Method name is required';
      isValid = false;
    }

    if (!this.methodData.returnTypeName || this.methodData.returnTypeName.trim().length === 0) {
      this.errors.returnTypeName = 'Return type is required';
      isValid = false;
    }

    if (!this.methodData.accessTypeName || this.methodData.accessTypeName.trim().length === 0) {
      this.errors.accessTypeName = 'Access type is required';
      isValid = false;
    }

    return isValid;
  }

  private clearAllErrors() {
    this.errors = {
      methodName: null,
      returnTypeName: null,
      accessTypeName: null
    };
  }

  private showMessage(text: string, type: 'success' | 'error') {
    this.message = text;
    this.messageType = type;
  }
} 