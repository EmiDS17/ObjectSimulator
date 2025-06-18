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
  ImplementInterfaceModel, 
  ImplementInterfaceMethodModel, 
  ImplementInterfaceParameterModel, 
  ImplementInterfaceLocalVariableModel, 
  ImplementInterfaceInnerMethodCallModel,
  ImplementInterfaceParameterInstanceModel
} from '../../../backend/services/class/models/implement-interface-model';

@Component({
  selector: 'app-implement-interface',
  standalone: true,
  imports: [CommonModule, RouterModule, InputComponent, CheckboxComponent, DropdownComponent, ButtonComponent, AlertComponent],
  template: `
    <div class="container">
      <div class="header">
        <h2 class="large-text">Implement Interface</h2>
        <p class="medium-text">Add interface implementation to your class</p>
      </div>
      
      <div class="form-container">
        <!-- Interface Name Input -->
        <app-input 
          label="Interface Name"
          type="text"
          [value]="interfaceData.interfaceName"
          [error]="errors.interfaceName"
          (valueChange)="onInterfaceNameChange($event)">
        </app-input>

        <!-- Methods Section -->
        <div class="section">
          <h3>Methods</h3>
          <div class="list-container">
            <div *ngFor="let method of interfaceData.methods; let i = index" class="method-container">
              <div class="method-header">
                <h4>Method {{ i + 1 }}</h4>
                <button class="remove-button" (click)="removeMethod(i)">
                  <i>delete</i>
                </button>
              </div>

              <!-- Method Basic Info -->
              <div class="method-basic-info">
                <app-input 
                  label="Method Name"
                  type="text"
                  [value]="method.methodName"
                  [error]="errors.methods?.[i]?.methodName ?? null"
                  (valueChange)="onMethodNameChange(i, $event)">
                </app-input>

                <app-input 
                  label="Return Type"
                  type="text"
                  [value]="method.returnTypeName"
                  [error]="errors.methods?.[i]?.returnTypeName ?? null"
                  placeholder="e.g., void, string, int"
                  (valueChange)="onMethodReturnTypeChange(i, $event)">
                </app-input>

                <app-dropdown 
                  label="Access Type"
                  [options]="accessTypeOptions"
                  [value]="method.accessTypeName"
                  [error]="errors.methods?.[i]?.accessTypeName ?? null"
                  (valueChange)="onMethodAccessTypeChange(i, $event)">
                </app-dropdown>
              </div>

              <!-- Method Modifiers -->
              <div class="method-modifiers">
                <app-checkbox 
                  label="Abstract"
                  [value]="method.isAbstract"
                  (valueChange)="onMethodModifierChange(i, 'isAbstract', $event)">
                </app-checkbox>

                <app-checkbox 
                  label="Sealed"
                  [value]="method.isSealed"
                  (valueChange)="onMethodModifierChange(i, 'isSealed', $event)">
                </app-checkbox>

                <app-checkbox 
                  label="Static"
                  [value]="method.isStatic"
                  (valueChange)="onMethodModifierChange(i, 'isStatic', $event)">
                </app-checkbox>

                <app-checkbox 
                  label="Virtual"
                  [value]="method.isVirtual"
                  (valueChange)="onMethodModifierChange(i, 'isVirtual', $event)">
                </app-checkbox>

                <app-checkbox 
                  label="Override"
                  [value]="method.isOverride"
                  (valueChange)="onMethodModifierChange(i, 'isOverride', $event)">
                </app-checkbox>
              </div>

              <!-- Parameters -->
              <div class="subsection">
                <h5>Parameters</h5>
                <div *ngFor="let param of method.parameters; let j = index" class="list-item">
                  <app-input 
                    label="Parameter Name"
                    type="text"
                    [value]="param.parameterName"
                    [error]="errors.methods?.[i]?.parameters?.[j]?.parameterName ?? null"
                    (valueChange)="onParameterNameChange(i, j, $event)">
                  </app-input>
                  <app-input 
                    label="Reference Type"
                    type="text"
                    [value]="param.referenceTypeName"
                    [error]="errors.methods?.[i]?.parameters?.[j]?.referenceTypeName ?? null"
                    (valueChange)="onParameterTypeChange(i, j, $event)">
                  </app-input>
                  <button class="remove-button" (click)="removeParameter(i, j)">
                    <i>delete</i>
                  </button>
                </div>
                <button class="add-button" (click)="addParameter(i)">
                  <i>add</i>
                  <span>Add Parameter</span>
                </button>
              </div>

              <!-- Local Variables -->
              <div class="subsection">
                <h5>Local Variables</h5>
                <div *ngFor="let variable of method.localVariables; let j = index" class="list-item">
                  <app-input 
                    label="Variable Name"
                    type="text"
                    [value]="variable.localVariableName"
                    [error]="errors.methods?.[i]?.localVariables?.[j]?.localVariableName ?? null"
                    (valueChange)="onVariableNameChange(i, j, $event)">
                  </app-input>
                  <app-input 
                    label="Reference Type"
                    type="text"
                    [value]="variable.referenceTypeName"
                    [error]="errors.methods?.[i]?.localVariables?.[j]?.referenceTypeName ?? null"
                    (valueChange)="onVariableReferenceTypeChange(i, j, $event)">
                  </app-input>
                  <app-input 
                    label="Instance Type"
                    type="text"
                    [value]="variable.instanceTypeName"
                    [error]="errors.methods?.[i]?.localVariables?.[j]?.instanceTypeName ?? null"
                    (valueChange)="onVariableInstanceTypeChange(i, j, $event)">
                  </app-input>
                  <button class="remove-button" (click)="removeLocalVariable(i, j)">
                    <i>delete</i>
                  </button>
                </div>
                <button class="add-button" (click)="addLocalVariable(i)">
                  <i>add</i>
                  <span>Add Local Variable</span>
                </button>
              </div>

              <!-- Inner Method Calls -->
              <div class="subsection">
                <h5>Inner Method Calls</h5>
                <div *ngFor="let innerMethod of method.innerMethodCalls; let j = index" class="inner-method-container">
                  <div class="list-item">
                    <app-input 
                      label="Inner Method ID"
                      type="number"
                      [value]="innerMethod.innerMethodId.toString()"
                      [error]="errors.methods?.[i]?.innerMethodCalls?.[j]?.innerMethodId ?? null"
                      (valueChange)="onInnerMethodIdChange(i, j, $event)">
                    </app-input>
                    <app-input 
                      label="Caller Name"
                      type="text"
                      [value]="innerMethod.callerName"
                      [error]="errors.methods?.[i]?.innerMethodCalls?.[j]?.callerName ?? null"
                      (valueChange)="onInnerMethodCallerChange(i, j, $event)">
                    </app-input>
                    <button class="remove-button" (click)="removeInnerMethod(i, j)">
                      <i>delete</i>
                    </button>
                  </div>
                  
                  <!-- Parameter Instances -->
                  <div class="parameter-instances">
                    <h6>Parameter Instances</h6>
                    <div *ngFor="let paramInstance of innerMethod.parameterInstances; let k = index" class="list-item">
                      <app-input 
                        label="Parameter Name"
                        type="text"
                        [value]="paramInstance.parameterName"
                        [error]="errors.methods?.[i]?.innerMethodCalls?.[j]?.parameterInstances?.[k]?.parameterName ?? null"
                        (valueChange)="onParameterInstanceNameChange(i, j, k, $event)">
                      </app-input>
                      <app-input 
                        label="Instance Type"
                        type="text"
                        [value]="paramInstance.instanceTypeName"
                        [error]="errors.methods?.[i]?.innerMethodCalls?.[j]?.parameterInstances?.[k]?.instanceTypeName ?? null"
                        (valueChange)="onParameterInstanceTypeChange(i, j, k, $event)">
                      </app-input>
                      <button class="remove-button" (click)="removeParameterInstance(i, j, k)">
                        <i>delete</i>
                      </button>
                    </div>
                    <button class="add-button small" (click)="addParameterInstance(i, j)">
                      <i>add</i>
                      <span>Add Parameter Instance</span>
                    </button>
                  </div>
                </div>
                <button class="add-button" (click)="addInnerMethod(i)">
                  <i>add</i>
                  <span>Add Inner Method Call</span>
                </button>
              </div>
            </div>
          </div>
          <button class="add-button" (click)="addMethod()">
            <i>add</i>
            <span>Add Method</span>
          </button>
        </div>

        <!-- Action Buttons -->
        <div class="actions">
          <app-button 
            text="Implement Interface"
            className="primary"
            [onClick]="implementInterface"
            [disabled]="isLoading">
            <i>integration_instructions</i>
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
  styleUrls: ['./implement-interface.component.css']
})
export class ImplementInterfaceComponent implements OnInit {
  classId: number = 0;
  interfaceData: ImplementInterfaceModel = {
    interfaceName: '',
    methods: []
  };
  
  accessTypeOptions = ['public', 'private', 'protected'];
  
  errors = {
    interfaceName: null as string | null,
    methods: [] as Array<{
      methodName: string | null,
      returnTypeName: string | null,
      accessTypeName: string | null,
      parameters: Array<{ parameterName: string | null, referenceTypeName: string | null }>,
      localVariables: Array<{ localVariableName: string | null, referenceTypeName: string | null, instanceTypeName: string | null }>,
      innerMethodCalls: Array<{
        innerMethodId: string | null,
        callerName: string | null,
        parameterInstances: Array<{ parameterName: string | null, instanceTypeName: string | null }>
      }>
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

  onInterfaceNameChange(value: string) {
    this.interfaceData.interfaceName = value;
    this.clearError('interfaceName');
  }

  // Method management
  addMethod() {
    const newMethod: ImplementInterfaceMethodModel = {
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
    this.interfaceData.methods.push(newMethod);
    this.errors.methods.push({
      methodName: null,
      returnTypeName: null,
      accessTypeName: null,
      parameters: [],
      localVariables: [],
      innerMethodCalls: []
    });
  }

  removeMethod(index: number) {
    this.interfaceData.methods.splice(index, 1);
    this.errors.methods.splice(index, 1);
  }

  onMethodNameChange(methodIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].methodName = value;
    this.errors.methods[methodIndex].methodName = null;
  }

  onMethodReturnTypeChange(methodIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].returnTypeName = value;
    this.errors.methods[methodIndex].returnTypeName = null;
  }

  onMethodAccessTypeChange(methodIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].accessTypeName = value;
    this.errors.methods[methodIndex].accessTypeName = null;
  }

  onMethodModifierChange(methodIndex: number, modifier: keyof ImplementInterfaceMethodModel, value: boolean) {
    (this.interfaceData.methods[methodIndex] as any)[modifier] = value;
  }

  // Parameter management
  addParameter(methodIndex: number) {
    this.interfaceData.methods[methodIndex].parameters.push({ parameterName: '', referenceTypeName: '' });
    this.errors.methods[methodIndex].parameters.push({ parameterName: null, referenceTypeName: null });
  }

  removeParameter(methodIndex: number, paramIndex: number) {
    this.interfaceData.methods[methodIndex].parameters.splice(paramIndex, 1);
    this.errors.methods[methodIndex].parameters.splice(paramIndex, 1);
  }

  onParameterNameChange(methodIndex: number, paramIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].parameters[paramIndex].parameterName = value;
    this.errors.methods[methodIndex].parameters[paramIndex].parameterName = null;
  }

  onParameterTypeChange(methodIndex: number, paramIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].parameters[paramIndex].referenceTypeName = value;
    this.errors.methods[methodIndex].parameters[paramIndex].referenceTypeName = null;
  }

  // Local variable management
  addLocalVariable(methodIndex: number) {
    this.interfaceData.methods[methodIndex].localVariables.push({ 
      localVariableName: '', 
      referenceTypeName: '', 
      instanceTypeName: '' 
    });
    this.errors.methods[methodIndex].localVariables.push({ 
      localVariableName: null, 
      referenceTypeName: null, 
      instanceTypeName: null 
    });
  }

  removeLocalVariable(methodIndex: number, varIndex: number) {
    this.interfaceData.methods[methodIndex].localVariables.splice(varIndex, 1);
    this.errors.methods[methodIndex].localVariables.splice(varIndex, 1);
  }

  onVariableNameChange(methodIndex: number, varIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].localVariables[varIndex].localVariableName = value;
    this.errors.methods[methodIndex].localVariables[varIndex].localVariableName = null;
  }

  onVariableReferenceTypeChange(methodIndex: number, varIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].localVariables[varIndex].referenceTypeName = value;
    this.errors.methods[methodIndex].localVariables[varIndex].referenceTypeName = null;
  }

  onVariableInstanceTypeChange(methodIndex: number, varIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].localVariables[varIndex].instanceTypeName = value;
    this.errors.methods[methodIndex].localVariables[varIndex].instanceTypeName = null;
  }

  // Inner method management
  addInnerMethod(methodIndex: number) {
    this.interfaceData.methods[methodIndex].innerMethodCalls.push({ 
      innerMethodId: 0, 
      callerName: '', 
      parameterInstances: [] 
    });
    this.errors.methods[methodIndex].innerMethodCalls.push({ 
      innerMethodId: null, 
      callerName: null, 
      parameterInstances: [] 
    });
  }

  removeInnerMethod(methodIndex: number, innerIndex: number) {
    this.interfaceData.methods[methodIndex].innerMethodCalls.splice(innerIndex, 1);
    this.errors.methods[methodIndex].innerMethodCalls.splice(innerIndex, 1);
  }

  onInnerMethodIdChange(methodIndex: number, innerIndex: number, value: string) {
    const numValue = parseInt(value);
    if (!isNaN(numValue)) {
      this.interfaceData.methods[methodIndex].innerMethodCalls[innerIndex].innerMethodId = numValue;
      this.errors.methods[methodIndex].innerMethodCalls[innerIndex].innerMethodId = null;
    }
  }

  onInnerMethodCallerChange(methodIndex: number, innerIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].innerMethodCalls[innerIndex].callerName = value;
    this.errors.methods[methodIndex].innerMethodCalls[innerIndex].callerName = null;
  }

  // Parameter instance management
  addParameterInstance(methodIndex: number, innerIndex: number) {
    this.interfaceData.methods[methodIndex].innerMethodCalls[innerIndex].parameterInstances.push({ 
      parameterName: '', 
      instanceTypeName: '' 
    });
    this.errors.methods[methodIndex].innerMethodCalls[innerIndex].parameterInstances.push({ 
      parameterName: null, 
      instanceTypeName: null 
    });
  }

  removeParameterInstance(methodIndex: number, innerIndex: number, paramInstIndex: number) {
    this.interfaceData.methods[methodIndex].innerMethodCalls[innerIndex].parameterInstances.splice(paramInstIndex, 1);
    this.errors.methods[methodIndex].innerMethodCalls[innerIndex].parameterInstances.splice(paramInstIndex, 1);
  }

  onParameterInstanceNameChange(methodIndex: number, innerIndex: number, paramInstIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].innerMethodCalls[innerIndex].parameterInstances[paramInstIndex].parameterName = value;
    this.errors.methods[methodIndex].innerMethodCalls[innerIndex].parameterInstances[paramInstIndex].parameterName = null;
  }

  onParameterInstanceTypeChange(methodIndex: number, innerIndex: number, paramInstIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].innerMethodCalls[innerIndex].parameterInstances[paramInstIndex].instanceTypeName = value;
    this.errors.methods[methodIndex].innerMethodCalls[innerIndex].parameterInstances[paramInstIndex].instanceTypeName = null;
  }

  implementInterface = () => {
    if (this.validateForm()) {
      this.isLoading = true;
      this.message = '';

      this.classService.implementInterface(this.classId, this.interfaceData).subscribe({
        next: () => {
          this.isLoading = false;
          this.showMessage('Interface implemented successfully!', 'success');
          setTimeout(() => {
            this.router.navigate(['/class-list']);
          }, 1500);
        },
        error: (error) => {
          this.isLoading = false;
          this.showMessage(error.error?.message || 'An error occurred while implementing the interface', 'error');
          console.error('Error implementing interface:', error);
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

    if (!this.interfaceData.interfaceName || this.interfaceData.interfaceName.trim().length === 0) {
      this.errors.interfaceName = 'Interface name is required';
      isValid = false;
    }

    if (this.interfaceData.methods.length === 0) {
      this.showMessage('At least one method is required', 'error');
      isValid = false;
    }

    // Validate methods
    this.interfaceData.methods.forEach((method, methodIndex) => {
      if (!method.methodName || method.methodName.trim().length === 0) {
        this.errors.methods[methodIndex].methodName = 'Method name is required';
        isValid = false;
      }
      if (!method.returnTypeName || method.returnTypeName.trim().length === 0) {
        this.errors.methods[methodIndex].returnTypeName = 'Return type is required';
        isValid = false;
      }
      if (!method.accessTypeName || method.accessTypeName.trim().length === 0) {
        this.errors.methods[methodIndex].accessTypeName = 'Access type is required';
        isValid = false;
      }

      // Validate parameters
      method.parameters.forEach((param, paramIndex) => {
        if (!param.parameterName || param.parameterName.trim().length === 0) {
          this.errors.methods[methodIndex].parameters[paramIndex].parameterName = 'Parameter name is required';
          isValid = false;
        }
        if (!param.referenceTypeName || param.referenceTypeName.trim().length === 0) {
          this.errors.methods[methodIndex].parameters[paramIndex].referenceTypeName = 'Reference type is required';
          isValid = false;
        }
      });

      // Validate local variables
      method.localVariables.forEach((variable, varIndex) => {
        if (!variable.localVariableName || variable.localVariableName.trim().length === 0) {
          this.errors.methods[methodIndex].localVariables[varIndex].localVariableName = 'Variable name is required';
          isValid = false;
        }
        if (!variable.referenceTypeName || variable.referenceTypeName.trim().length === 0) {
          this.errors.methods[methodIndex].localVariables[varIndex].referenceTypeName = 'Reference type is required';
          isValid = false;
        }
        if (!variable.instanceTypeName || variable.instanceTypeName.trim().length === 0) {
          this.errors.methods[methodIndex].localVariables[varIndex].instanceTypeName = 'Instance type is required';
          isValid = false;
        }
      });

      // Validate inner methods
      method.innerMethodCalls.forEach((innerMethod, innerIndex) => {
        if (isNaN(innerMethod.innerMethodId)) {
          this.errors.methods[methodIndex].innerMethodCalls[innerIndex].innerMethodId = 'Inner Method ID must be a number';
          isValid = false;
        }
        if (!innerMethod.callerName || innerMethod.callerName.trim().length === 0) {
          this.errors.methods[methodIndex].innerMethodCalls[innerIndex].callerName = 'Caller name is required';
          isValid = false;
        }

        // Validate parameter instances
        innerMethod.parameterInstances.forEach((paramInstance, paramInstIndex) => {
          if (!paramInstance.parameterName || paramInstance.parameterName.trim().length === 0) {
            this.errors.methods[methodIndex].innerMethodCalls[innerIndex].parameterInstances[paramInstIndex].parameterName = 'Parameter name is required';
            isValid = false;
          }
          if (!paramInstance.instanceTypeName || paramInstance.instanceTypeName.trim().length === 0) {
            this.errors.methods[methodIndex].innerMethodCalls[innerIndex].parameterInstances[paramInstIndex].instanceTypeName = 'Instance type is required';
            isValid = false;
          }
        });
      });
    });

    return isValid;
  }

  private clearError(field: keyof typeof this.errors) {
    if (field === 'methods') {
      this.errors[field] = [];
    } else {
      this.errors[field] = null;
    }
  }

  private clearAllErrors() {
    this.errors = {
      interfaceName: null,
      methods: []
    };
  }

  private showMessage(text: string, type: 'success' | 'error') {
    this.message = text;
    this.messageType = type;
  }
} 