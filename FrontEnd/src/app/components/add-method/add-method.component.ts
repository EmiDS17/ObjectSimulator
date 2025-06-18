import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { CheckboxComponent } from '../../Oldcomponents/checkbox/checkbox.component';
import { DropdownComponent } from '../../Oldcomponents/dropdown/dropdown.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';
import { ClassService } from '../../../backend/services/class/class.service';
import { MethodCreateModel, MethodParameterModel, MethodLocalVariableModel, InnerMethodCallModel, ParameterInstanceModel } from '../../../backend/services/class/models/method-create-model';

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

        <!-- Method Modifiers -->
        <div class="method-modifiers">
          <app-checkbox 
            label="Abstract Method"
            [value]="methodData.isAbstract"
            (valueChange)="onAbstractChange($event)">
          </app-checkbox>

          <app-checkbox 
            label="Sealed Method"
            [value]="methodData.isSealed"
            (valueChange)="onSealedChange($event)">
          </app-checkbox>

          <app-checkbox 
            label="Static Method"
            [value]="methodData.isStatic"
            (valueChange)="onStaticChange($event)">
          </app-checkbox>

          <app-checkbox 
            label="Virtual Method"
            [value]="methodData.isVirtual"
            (valueChange)="onVirtualChange($event)">
          </app-checkbox>

          <app-checkbox 
            label="Override Method"
            [value]="methodData.isOverride"
            (valueChange)="onOverrideChange($event)">
          </app-checkbox>
        </div>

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
                label="Reference Type"
                type="text"
                [value]="param.referenceTypeName"
                [error]="errors.parameters?.[i]?.referenceTypeName ?? null"
                placeholder="e.g., string, int, MyClass"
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
                label="Reference Type"
                type="text"
                [value]="variable.referenceTypeName"
                [error]="errors.localVariables?.[i]?.referenceTypeName ?? null"
                placeholder="e.g., string, int, MyClass"
                (valueChange)="onVariableReferenceTypeChange(i, $event)">
              </app-input>
              <app-input 
                label="Instance Type"
                type="text"
                [value]="variable.instanceTypeName"
                [error]="errors.localVariables?.[i]?.instanceTypeName ?? null"
                placeholder="e.g., string, int, MyClass"
                (valueChange)="onVariableInstanceTypeChange(i, $event)">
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
          <h3>Inner Method Calls</h3>
          <div class="list-container">
            <div *ngFor="let innerMethod of methodData.innerMethodCalls; let i = index" class="inner-method-container">
              <div class="list-item">
                <app-input 
                  label="Inner Method ID"
                  type="number"
                  [value]="innerMethod.innerMethodId.toString()"
                  [error]="errors.innerMethodCalls?.[i]?.innerMethodId ?? null"
                  (valueChange)="onInnerMethodIdChange(i, $event)">
                </app-input>
                <app-input 
                  label="Caller Name"
                  type="text"
                  [value]="innerMethod.callerName"
                  [error]="errors.innerMethodCalls?.[i]?.callerName ?? null"
                  (valueChange)="onInnerMethodCallerChange(i, $event)">
                </app-input>
                <button class="remove-button" (click)="removeInnerMethod(i)">
                  <i>delete</i>
                </button>
              </div>
              
              <!-- Parameter Instances for Inner Method -->
              <div class="parameter-instances">
                <h4>Parameter Instances</h4>
                <div *ngFor="let paramInstance of innerMethod.parameterInstances; let j = index" class="list-item">
                  <app-input 
                    label="Parameter Name"
                    type="text"
                    [value]="paramInstance.parameterName"
                    [error]="errors.innerMethodCalls?.[i]?.parameterInstances?.[j]?.parameterName ?? null"
                    (valueChange)="onParameterInstanceNameChange(i, j, $event)">
                  </app-input>
                  <app-input 
                    label="Instance Type"
                    type="text"
                    [value]="paramInstance.instanceTypeName"
                    [error]="errors.innerMethodCalls?.[i]?.parameterInstances?.[j]?.instanceTypeName ?? null"
                    (valueChange)="onParameterInstanceTypeChange(i, j, $event)">
                  </app-input>
                  <button class="remove-button" (click)="removeParameterInstance(i, j)">
                    <i>delete</i>
                  </button>
                </div>
                <button class="add-button small" (click)="addParameterInstance(i)">
                  <i>add</i>
                  <span>Add Parameter Instance</span>
                </button>
              </div>
            </div>
          </div>
          <button class="add-button" (click)="addInnerMethod()">
            <i>add</i>
            <span>Add Inner Method Call</span>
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
    isStatic: false,
    isVirtual: false,
    isOverride: false,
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
    parameters: [] as Array<{ parameterName: string | null, referenceTypeName: string | null }>,
    localVariables: [] as Array<{ localVariableName: string | null, referenceTypeName: string | null, instanceTypeName: string | null }>,
    innerMethodCalls: [] as Array<{ 
      innerMethodId: string | null, 
      callerName: string | null,
      parameterInstances: Array<{ parameterName: string | null, instanceTypeName: string | null }>
    }>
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

  onStaticChange(value: boolean) {
    this.methodData.isStatic = value;
  }

  onVirtualChange(value: boolean) {
    this.methodData.isVirtual = value;
  }

  onOverrideChange(value: boolean) {
    this.methodData.isOverride = value;
  }

  addParameter() {
    this.methodData.parameters.push({ parameterName: '', referenceTypeName: '' });
    this.errors.parameters.push({ parameterName: null, referenceTypeName: null });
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
    this.methodData.parameters[index].referenceTypeName = value;
    this.errors.parameters[index].referenceTypeName = null;
  }

  addVariable() {
    this.methodData.localVariables.push({ localVariableName: '', referenceTypeName: '', instanceTypeName: '' });
    this.errors.localVariables.push({ localVariableName: null, referenceTypeName: null, instanceTypeName: null });
  }

  removeVariable(index: number) {
    this.methodData.localVariables.splice(index, 1);
    this.errors.localVariables.splice(index, 1);
  }

  onVariableNameChange(index: number, value: string) {
    this.methodData.localVariables[index].localVariableName = value;
    this.errors.localVariables[index].localVariableName = null;
  }

  onVariableReferenceTypeChange(index: number, value: string) {
    this.methodData.localVariables[index].referenceTypeName = value;
    this.errors.localVariables[index].referenceTypeName = null;
  }

  onVariableInstanceTypeChange(index: number, value: string) {
    this.methodData.localVariables[index].instanceTypeName = value;
    this.errors.localVariables[index].instanceTypeName = null;
  }

  addInnerMethod() {
    this.methodData.innerMethodCalls.push({ innerMethodId: 0, callerName: '', parameterInstances: [] });
    this.errors.innerMethodCalls.push({ innerMethodId: null, callerName: null, parameterInstances: [] });
  }

  removeInnerMethod(index: number) {
    this.methodData.innerMethodCalls.splice(index, 1);
    this.errors.innerMethodCalls.splice(index, 1);
  }

  onInnerMethodIdChange(index: number, value: string) {
    const numValue = parseInt(value);
    if (!isNaN(numValue)) {
      this.methodData.innerMethodCalls[index].innerMethodId = numValue;
      this.errors.innerMethodCalls[index].innerMethodId = null;
    }
  }

  onInnerMethodCallerChange(index: number, value: string) {
    this.methodData.innerMethodCalls[index].callerName = value;
    this.errors.innerMethodCalls[index].callerName = null;
  }

  addParameterInstance(innerMethodIndex: number) {
    this.methodData.innerMethodCalls[innerMethodIndex].parameterInstances.push({ parameterName: '', instanceTypeName: '' });
    this.errors.innerMethodCalls[innerMethodIndex].parameterInstances.push({ parameterName: null, instanceTypeName: null });
  }

  removeParameterInstance(innerMethodIndex: number, paramInstanceIndex: number) {
    this.methodData.innerMethodCalls[innerMethodIndex].parameterInstances.splice(paramInstanceIndex, 1);
    this.errors.innerMethodCalls[innerMethodIndex].parameterInstances.splice(paramInstanceIndex, 1);
  }

  onParameterInstanceNameChange(innerMethodIndex: number, paramInstanceIndex: number, value: string) {
    this.methodData.innerMethodCalls[innerMethodIndex].parameterInstances[paramInstanceIndex].parameterName = value;
    this.errors.innerMethodCalls[innerMethodIndex].parameterInstances[paramInstanceIndex].parameterName = null;
  }

  onParameterInstanceTypeChange(innerMethodIndex: number, paramInstanceIndex: number, value: string) {
    this.methodData.innerMethodCalls[innerMethodIndex].parameterInstances[paramInstanceIndex].instanceTypeName = value;
    this.errors.innerMethodCalls[innerMethodIndex].parameterInstances[paramInstanceIndex].instanceTypeName = null;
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
          this.isLoading = false;
          this.showMessage('Method created successfully!', 'success');
          setTimeout(() => {
            this.router.navigate(['/class-list']);
          }, 1500);
        },
        error: (error) => {
          this.isLoading = false;
          this.showMessage(error.error?.message || 'An error occurred while creating the method', 'error');
          console.error('Error creating method:', error);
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
      if (!param.referenceTypeName || param.referenceTypeName.trim().length === 0) {
        this.errors.parameters[index].referenceTypeName = 'Reference type is required';
        isValid = false;
      }
    });

    // Validate local variables
    this.methodData.localVariables.forEach((variable, index) => {
      if (!variable.localVariableName || variable.localVariableName.trim().length === 0) {
        this.errors.localVariables[index].localVariableName = 'Variable name is required';
        isValid = false;
      }
      if (!variable.referenceTypeName || variable.referenceTypeName.trim().length === 0) {
        this.errors.localVariables[index].referenceTypeName = 'Reference type is required';
        isValid = false;
      }
      if (!variable.instanceTypeName || variable.instanceTypeName.trim().length === 0) {
        this.errors.localVariables[index].instanceTypeName = 'Instance type is required';
        isValid = false;
      }
    });

    // Validate inner methods
    this.methodData.innerMethodCalls.forEach((innerMethod, index) => {
      if (isNaN(innerMethod.innerMethodId)) {
        this.errors.innerMethodCalls[index].innerMethodId = 'Inner Method ID must be a number';
        isValid = false;
      }
      if (!innerMethod.callerName || innerMethod.callerName.trim().length === 0) {
        this.errors.innerMethodCalls[index].callerName = 'Caller name is required';
        isValid = false;
      }

      // Validate parameter instances
      innerMethod.parameterInstances.forEach((paramInstance, paramIndex) => {
        if (!paramInstance.parameterName || paramInstance.parameterName.trim().length === 0) {
          this.errors.innerMethodCalls[index].parameterInstances[paramIndex].parameterName = 'Parameter name is required';
          isValid = false;
        }
        if (!paramInstance.instanceTypeName || paramInstance.instanceTypeName.trim().length === 0) {
          this.errors.innerMethodCalls[index].parameterInstances[paramIndex].instanceTypeName = 'Instance type is required';
          isValid = false;
        }
      });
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