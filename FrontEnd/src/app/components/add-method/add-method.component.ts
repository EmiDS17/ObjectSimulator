import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { CheckboxComponent } from '../../Oldcomponents/checkbox/checkbox.component';
import { DropdownComponent } from '../../Oldcomponents/dropdown/dropdown.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';
import { ClassService } from '../../../backend/services/class/class.service';
import { MethodCreateModel, MethodParameterModel, MethodLocalVariableModel, InnerMethodCallModel } from '../../../backend/services/class/models/method-create-model';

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
        <!-- Method Name Input -->
        <app-input 
          label="Method Name"
          type="text"
          [value]="methodData.methodName"
          [error]="errors.methodName"
          (valueChange)="onNameChange($event)">
        </app-input>

        <!-- Return Type Input -->
        <app-input 
          label="Return Type"
          type="text"
          [value]="methodData.returnTypeName"
          [error]="errors.returnTypeName"
          placeholder="e.g., void, string, int, etc."
          (valueChange)="onReturnTypeChange($event)">
        </app-input>

        <!-- Access Modifier Dropdown -->
        <app-dropdown 
          label="Access Modifier"
          [options]="accessModifierOptions"
          [value]="getAccessTypeText(methodData.accessTypeName)"
          [error]="errors.accessTypeName"
          (valueChange)="onAccessTypeChange($event)">
        </app-dropdown>

        <!-- Abstract Checkbox -->
        <app-checkbox 
          label="Abstract Method"
          [value]="methodData.isAbstract"
          (valueChange)="onAbstractChange($event)">
        </app-checkbox>

        <!-- Sealed Checkbox -->
        <app-checkbox 
          label="Sealed Method"
          [value]="methodData.isSealed"
          (valueChange)="onSealedChange($event)">
        </app-checkbox>

        <!-- Parameters Section -->
        <div class="section">
          <h3>Parameters</h3>
          <div class="list-container">
            <div *ngFor="let param of methodData.parameters; let i = index" class="list-item">
              <app-input 
                label="Parameter Name"
                type="text"
                [value]="param.parameterName"
                [error]="errors.parameters?.[i]?.parameterName ?? null"
                (valueChange)="onParameterNameChange(i, $event)">
              </app-input>
              <app-input 
                label="Parameter Type"
                type="text"
                [value]="param.simulatedTypeName"
                [error]="errors.parameters?.[i]?.simulatedTypeName ?? null"
                (valueChange)="onParameterTypeChange(i, $event)">
              </app-input>
              <button class="remove-button" (click)="removeParameter(i)">
                <i>delete</i>
              </button>
            </div>
          </div>
          <button class="add-button" (click)="addParameter()">
            <i>add</i>
            <span>Add Parameter</span>
          </button>
        </div>

        <!-- Local Variables Section -->
        <div class="section">
          <h3>Local Variables</h3>
          <div class="list-container">
            <div *ngFor="let variable of methodData.localVariables; let i = index" class="list-item">
              <app-input 
                label="Variable Name"
                type="text"
                [value]="variable.localVariableName"
                [error]="errors.localVariables?.[i]?.localVariableName ?? null"
                (valueChange)="onVariableNameChange(i, $event)">
              </app-input>
              <app-input 
                label="Variable Type"
                type="text"
                [value]="variable.simulatedTypeName"
                [error]="errors.localVariables?.[i]?.simulatedTypeName ?? null"
                (valueChange)="onVariableTypeChange(i, $event)">
              </app-input>
              <button class="remove-button" (click)="removeVariable(i)">
                <i>delete</i>
              </button>
            </div>
          </div>
          <button class="add-button" (click)="addVariable()">
            <i>add</i>
            <span>Add Local Variable</span>
          </button>
        </div>

        <!-- Inner Methods Section -->
        <div class="section">
          <h3>Inner Methods</h3>
          <div class="list-container">
            <div *ngFor="let innerMethod of methodData.innerMethodCalls; let i = index" class="list-item">
              <app-input 
                label="Caller Name"
                type="text"
                [value]="innerMethod.callerName"
                [error]="errors.innerMethodCalls?.[i]?.callerName ?? null"
                (valueChange)="onInnerMethodCallerChange(i, $event)">
              </app-input>
              <app-input 
                label="Inner Method ID"
                type="number"
                [value]="innerMethod.innerMethodId.toString()"
                [error]="errors.innerMethodCalls?.[i]?.innerMethodId ?? null"
                (valueChange)="onInnerMethodIdChange(i, $event)">
              </app-input>
              <button class="remove-button" (click)="removeInnerMethod(i)">
                <i>delete</i>
              </button>
            </div>
          </div>
          <button class="add-button" (click)="addInnerMethod()">
            <i>add</i>
            <span>Add Inner Method</span>
          </button>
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
    returnTypeName: '',
    accessTypeName: 'public',
    parameters: [],
    localVariables: [],
    innerMethodCalls: []
  };
  
  accessModifierOptions = ['public', 'private', 'protected'];
  accessTypeMap = {
    'public': 1,
    'private': 2,
    'protected': 3
  };
  
  errors = {
    methodName: null as string | null,
    returnTypeName: null as string | null,
    accessTypeName: null as string | null,
    parameters: [] as Array<{ parameterName: string | null, simulatedTypeName: string | null }>,
    localVariables: [] as Array<{ localVariableName: string | null, simulatedTypeName: string | null }>,
    innerMethodCalls: [] as Array<{ callerName: string | null, innerMethodId: string | null }>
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

  onNameChange(value: string) {
    this.methodData.methodName = value;
    this.clearError('methodName');
  }

  onReturnTypeChange(value: string) {
    this.methodData.returnTypeName = value;
    this.clearError('returnTypeName');
  }

  onAccessTypeChange(value: string) {
    this.methodData.accessTypeName = value;
    this.clearError('accessTypeName');
  }

  onAbstractChange(value: boolean) {
    this.methodData.isAbstract = value;
  }

  onSealedChange(value: boolean) {
    this.methodData.isSealed = value;
  }

  addParameter() {
    this.methodData.parameters.push({ parameterName: '', simulatedTypeName: '' });
    this.errors.parameters.push({ parameterName: null, simulatedTypeName: null });
  }

  removeParameter(index: number) {
    this.methodData.parameters.splice(index, 1);
    this.errors.parameters.splice(index, 1);
  }

  onParameterNameChange(index: number, value: string) {
    this.methodData.parameters[index].parameterName = value;
    this.errors.parameters[index].parameterName = null;
  }

  onParameterTypeChange(index: number, value: string) {
    this.methodData.parameters[index].simulatedTypeName = value;
    this.errors.parameters[index].simulatedTypeName = null;
  }

  addVariable() {
    this.methodData.localVariables.push({ localVariableName: '', simulatedTypeName: '' });
    this.errors.localVariables.push({ localVariableName: null, simulatedTypeName: null });
  }

  removeVariable(index: number) {
    this.methodData.localVariables.splice(index, 1);
    this.errors.localVariables.splice(index, 1);
  }

  onVariableNameChange(index: number, value: string) {
    this.methodData.localVariables[index].localVariableName = value;
    this.errors.localVariables[index].localVariableName = null;
  }

  onVariableTypeChange(index: number, value: string) {
    this.methodData.localVariables[index].simulatedTypeName = value;
    this.errors.localVariables[index].simulatedTypeName = null;
  }

  addInnerMethod() {
    this.methodData.innerMethodCalls.push({ innerMethodId: 0, callerName: '' });
    this.errors.innerMethodCalls.push({ innerMethodId: null, callerName: null });
  }

  removeInnerMethod(index: number) {
    this.methodData.innerMethodCalls.splice(index, 1);
    this.errors.innerMethodCalls.splice(index, 1);
  }

  onInnerMethodCallerChange(index: number, value: string) {
    this.methodData.innerMethodCalls[index].callerName = value;
    this.errors.innerMethodCalls[index].callerName = null;
  }

  onInnerMethodIdChange(index: number, value: string) {
    const numValue = parseInt(value);
    if (!isNaN(numValue)) {
      this.methodData.innerMethodCalls[index].innerMethodId = numValue;
      this.errors.innerMethodCalls[index].innerMethodId = null;
    }
  }

  getAccessTypeText(value: string): string {
    return value || 'public';
  }

  addMethod = () => {
    if (this.validateForm()) {
      this.isLoading = true;
      this.message = '';

      this.classService.createMethod(this.classId, this.methodData).subscribe({
        next: () => {
          this.showMessage('Method created successfully!', 'success');
          setTimeout(() => {
            this.router.navigate(['/class-list']);
          }, 1500);
        },
        error: (error) => {
          this.showMessage(error.error.message, 'error');
          console.error('Error creating method:', error);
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

    if (!this.methodData.methodName || this.methodData.methodName.trim().length === 0) {
      this.errors.methodName = 'Method name is required';
      isValid = false;
    }

    if (!this.methodData.returnTypeName || this.methodData.returnTypeName.trim().length === 0) {
      this.errors.returnTypeName = 'Return type is required';
      isValid = false;
    }

    if (!this.methodData.accessTypeName) {
      this.errors.accessTypeName = 'Access type is required';
      isValid = false;
    }

    // Validate parameters
    this.methodData.parameters.forEach((param, index) => {
      if (!param.parameterName || param.parameterName.trim().length === 0) {
        this.errors.parameters[index].parameterName = 'Parameter name is required';
        isValid = false;
      }
      if (!param.simulatedTypeName || param.simulatedTypeName.trim().length === 0) {
        this.errors.parameters[index].simulatedTypeName = 'Parameter type is required';
        isValid = false;
      }
    });

    // Validate local variables
    this.methodData.localVariables.forEach((variable, index) => {
      if (!variable.localVariableName || variable.localVariableName.trim().length === 0) {
        this.errors.localVariables[index].localVariableName = 'Variable name is required';
        isValid = false;
      }
      if (!variable.simulatedTypeName || variable.simulatedTypeName.trim().length === 0) {
        this.errors.localVariables[index].simulatedTypeName = 'Variable type is required';
        isValid = false;
      }
    });

    // Validate inner methods
    this.methodData.innerMethodCalls.forEach((innerMethod, index) => {
      if (!innerMethod.callerName || innerMethod.callerName.trim().length === 0) {
        this.errors.innerMethodCalls[index].callerName = 'Caller name is required';
        isValid = false;
      }
      if (isNaN(innerMethod.innerMethodId)) {
        this.errors.innerMethodCalls[index].innerMethodId = 'Inner Method ID must be a number';
        isValid = false;
      }
    });

    return isValid;
  }

  private clearError(field: keyof typeof this.errors) {
    if (field === 'parameters' || field === 'localVariables' || field === 'innerMethodCalls') {
      this.errors[field] = [];
    } else {
      this.errors[field] = null;
    }
  }

  private clearAllErrors() {
    this.errors = {
      methodName: null,
      returnTypeName: null,
      accessTypeName: null,
      parameters: [],
      localVariables: [],
      innerMethodCalls: []
    };
  }

  private showMessage(text: string, type: 'success' | 'error') {
    this.message = text;
    this.messageType = type;
  }
} 