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

        <!-- Parameters Section -->
        <div class="parameters-section">
          <div class="section-header">
            <h4>Parameters</h4>
            <app-button 
              text="Add Parameter"
              className="secondary"
              [onClick]="addParameter">
              <i>add</i>
            </app-button>
          </div>

          <div *ngFor="let param of methodData.parameters; let i = index" class="parameter-item">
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
              (valueChange)="onParameterRefTypeChange(i, $event)">
            </app-input>

            <app-button 
              text="Remove"
              className="danger"
              [onClick]="getRemoveParameterFunction(i)">
              <i>delete</i>
            </app-button>
          </div>
        </div>

        <!-- Local Variables Section -->
        <div class="local-variables-section">
          <div class="section-header">
            <h4>Local Variables</h4>
            <app-button 
              text="Add Variable"
              className="secondary"
              [onClick]="addLocalVariable">
              <i>add</i>
            </app-button>
          </div>

          <div *ngFor="let variable of methodData.localVariables; let i = index" class="variable-item">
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
              (valueChange)="onVariableRefTypeChange(i, $event)">
            </app-input>

            <app-input 
              label="Instance Type"
              type="text"
              [value]="variable.instanceTypeName"
              [error]="errors.localVariables?.[i]?.instanceTypeName ?? null"
              (valueChange)="onVariableInstanceTypeChange(i, $event)">
            </app-input>

            <app-button 
              text="Remove"
              className="danger"
              [onClick]="getRemoveVariableFunction(i)">
              <i>delete</i>
            </app-button>
          </div>
        </div>

        <!-- Inner Methods Section -->
        <div class="inner-methods-section">
          <div class="section-header">
            <h4>Inner Method Calls</h4>
            <app-button 
              text="Add Inner Method"
              className="secondary"
              [onClick]="addInnerMethod">
              <i>add</i>
            </app-button>
          </div>

          <div *ngFor="let innerMethod of methodData.innerMethodCalls; let i = index" class="inner-method-item">
            <app-input 
              label="Inner Method ID"
              type="number"
              [value]="innerMethod.innerMethodId?.toString() || ''"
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

            <!-- Parameter Instances for Inner Method -->
            <div class="parameter-instances">
              <div class="subsection-header">
                <h5>Parameter Instances</h5>
                <app-button 
                  text="Add Instance"
                  className="tertiary"
                  [onClick]="getAddParameterInstanceFunction(i)">
                  <i>add</i>
                </app-button>
              </div>

              <div *ngFor="let paramInstance of innerMethod.parameterInstances; let j = index" class="param-instance-item">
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

                <app-button 
                  text="Remove"
                  className="danger"
                  [onClick]="getRemoveParameterInstanceFunction(i, j)">
                  <i>delete</i>
                </app-button>
              </div>
            </div>

            <app-button 
              text="Remove Inner Method"
              className="danger"
              [onClick]="getRemoveInnerMethodFunction(i)">
              <i>delete</i>
            </app-button>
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
    accessTypeName: null as string | null,
    parameters: [] as { parameterName: string | null; referenceTypeName: string | null }[],
    localVariables: [] as { localVariableName: string | null; referenceTypeName: string | null; instanceTypeName: string | null }[],
    innerMethodCalls: [] as { innerMethodId: string | null; callerName: string | null; parameterInstances: { parameterName: string | null; instanceTypeName: string | null }[] }[]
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

  addParameter = () => {
    this.methodData.parameters.push({ parameterName: '', referenceTypeName: '' });
    this.errors.parameters.push({ parameterName: null, referenceTypeName: null });
  }

  getRemoveParameterFunction = (index: number) => {
    return () => {
      this.methodData.parameters.splice(index, 1);
      this.errors.parameters.splice(index, 1);
    }
  }

  onParameterNameChange(index: number, value: string) {
    this.methodData.parameters[index].parameterName = value;
    if (this.errors.parameters[index]) {
      this.errors.parameters[index].parameterName = null;
    }
  }

  onParameterRefTypeChange(index: number, value: string) {
    this.methodData.parameters[index].referenceTypeName = value;
    if (this.errors.parameters[index]) {
      this.errors.parameters[index].referenceTypeName = null;
    }
  }

  addLocalVariable = () => {
    this.methodData.localVariables.push({ localVariableName: '', referenceTypeName: '', instanceTypeName: '' });
    this.errors.localVariables.push({ localVariableName: null, referenceTypeName: null, instanceTypeName: null });
  }

  getRemoveVariableFunction = (index: number) => {
    return () => {
      this.methodData.localVariables.splice(index, 1);
      this.errors.localVariables.splice(index, 1);
    }
  }

  onVariableNameChange(index: number, value: string) {
    this.methodData.localVariables[index].localVariableName = value;
    if (this.errors.localVariables[index]) {
      this.errors.localVariables[index].localVariableName = null;
    }
  }

  onVariableRefTypeChange(index: number, value: string) {
    this.methodData.localVariables[index].referenceTypeName = value;
    if (this.errors.localVariables[index]) {
      this.errors.localVariables[index].referenceTypeName = null;
    }
  }

  onVariableInstanceTypeChange(index: number, value: string) {
    this.methodData.localVariables[index].instanceTypeName = value;
    if (this.errors.localVariables[index]) {
      this.errors.localVariables[index].instanceTypeName = null;
    }
  }

  addInnerMethod = () => {
    this.methodData.innerMethodCalls.push({ innerMethodId: 0, callerName: '', parameterInstances: [] });
    this.errors.innerMethodCalls.push({ innerMethodId: null, callerName: null, parameterInstances: [] });
  }

  getRemoveInnerMethodFunction = (index: number) => {
    return () => {
      this.methodData.innerMethodCalls.splice(index, 1);
      this.errors.innerMethodCalls.splice(index, 1);
    }
  }

  onInnerMethodIdChange(index: number, value: string) {
    const numericValue = parseInt(value, 10);
    this.methodData.innerMethodCalls[index].innerMethodId = isNaN(numericValue) ? 0 : numericValue;
    if (this.errors.innerMethodCalls[index]) {
      this.errors.innerMethodCalls[index].innerMethodId = null;
    }
  }

  onInnerMethodCallerChange(index: number, value: string) {
    this.methodData.innerMethodCalls[index].callerName = value;
    if (this.errors.innerMethodCalls[index]) {
      this.errors.innerMethodCalls[index].callerName = null;
    }
  }

  getAddParameterInstanceFunction = (index: number) => {
    return () => {
      this.methodData.innerMethodCalls[index].parameterInstances.push({ parameterName: '', instanceTypeName: '' });
      this.errors.innerMethodCalls[index].parameterInstances.push({ parameterName: null, instanceTypeName: null });
    }
  }

  getRemoveParameterInstanceFunction = (index: number, instanceIndex: number) => {
    return () => {
      this.methodData.innerMethodCalls[index].parameterInstances.splice(instanceIndex, 1);
      this.errors.innerMethodCalls[index].parameterInstances.splice(instanceIndex, 1);
    }
  }

  onParameterInstanceNameChange(index: number, instanceIndex: number, value: string) {
    this.methodData.innerMethodCalls[index].parameterInstances[instanceIndex].parameterName = value;
    if (this.errors.innerMethodCalls[index] && this.errors.innerMethodCalls[index].parameterInstances[instanceIndex]) {
      this.errors.innerMethodCalls[index].parameterInstances[instanceIndex].parameterName = null;
    }
  }

  onParameterInstanceTypeChange(index: number, instanceIndex: number, value: string) {
    this.methodData.innerMethodCalls[index].parameterInstances[instanceIndex].instanceTypeName = value;
    if (this.errors.innerMethodCalls[index] && this.errors.innerMethodCalls[index].parameterInstances[instanceIndex]) {
      this.errors.innerMethodCalls[index].parameterInstances[instanceIndex].instanceTypeName = null;
    }
  }
} 