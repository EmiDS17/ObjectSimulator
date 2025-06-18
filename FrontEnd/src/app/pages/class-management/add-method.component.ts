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
        <div class="method-parameters">
          <h4>Parameters</h4>
          <app-button 
            text="Add Parameter"
            className="primary"
            [onClick]="addParameter">
            <i>add</i>
          </app-button>

          <div *ngFor="let param of methodData.parameters; let i = index" class="parameter-row">
            <app-input 
              label="Parameter Name"
              type="text"
              [value]="param.parameterName"
              (valueChange)="onParameterNameChange(i, $event)">
            </app-input>

            <app-input 
              label="Reference Type"
              type="text"
              [value]="param.referenceTypeName"
              (valueChange)="onParameterReferenceTypeChange(i, $event)">
            </app-input>

            <app-button 
              text="Remove"
              className="secondary"
              [onClick]="getRemoveParameterFunction(i)">
              <i>delete</i>
            </app-button>
          </div>
        </div>

        <!-- Local Variables Section -->
        <div class="method-local-variables">
          <h4>Local Variables</h4>
          <app-button 
            text="Add Local Variable"
            className="primary"
            [onClick]="addLocalVariable">
            <i>add</i>
          </app-button>

          <div *ngFor="let lv of methodData.localVariables; let i = index" class="local-variable-row">
            <app-input 
              label="Variable Name"
              type="text"
              [value]="lv.localVariableName"
              (valueChange)="onLocalVariableNameChange(i, $event)">
            </app-input>

            <app-input 
              label="Reference Type"
              type="text"
              [value]="lv.referenceTypeName"
              (valueChange)="onLocalReferenceTypeNameChange(i, $event)">
            </app-input>

            <app-input 
              label="Instance Type"
              type="text"
              [value]="lv.instanceTypeName"
              (valueChange)="onLocalInstanceTypeNameChange(i, $event)">
            </app-input>

            <app-button 
              text="Remove"
              className="secondary"
              [onClick]="getRemoveLocalVariableFunction(i)">
              <i>delete</i>
            </app-button>
          </div>
        </div>

        <!-- Inner Method Calls Section -->
        <div class="method-inner-calls">
          <h4>Inner Method Calls</h4>
          <app-button 
            text="Add Inner Method Call"
            className="primary"
            [onClick]="addInnerMethodCall">
            <i>add</i>
          </app-button>

          <div *ngFor="let call of methodData.innerMethodCalls; let i = index" class="inner-call-row">
            <app-input 
              label="Inner Method ID"
              type="number"
              [value]="call.innerMethodId"
              (valueChange)="onInnerMethodIdChange(i, $event)">
            </app-input>

            <app-input 
              label="Caller Name"
              type="text"
              [value]="call.callerName"
              (valueChange)="onCallerNameChange(i, $event)">
            </app-input>

            <!-- Parameter Instances for this inner call -->
            <div class="parameter-instances">
              <h5>Parameter Instances</h5>
              <app-button 
                text="Add Parameter Instance"
                className="primary"
                [onClick]="getAddParameterInstanceFunction(i)">
                <i>add</i>
              </app-button>

              <div *ngFor="let pInst of call.parameterInstances; let j = index" class="parameter-instance-row">
                <app-input 
                  label="Parameter Name"
                  type="text"
                  [value]="pInst.parameterName"
                  (valueChange)="onParameterInstanceNameChange(i, j, $event)">
                </app-input>

                <app-input 
                  label="Instance Type Name"
                  type="text"
                  [value]="pInst.instanceTypeName"
                  (valueChange)="onInstanceTypeNameChange(i, j, $event)">
                </app-input>

                <app-button 
                  text="Remove"
                  className="secondary"
                  [onClick]="getRemoveParameterInstanceFunction(i, j)">
                  <i>delete</i>
                </app-button>
              </div>
            </div>

            <app-button 
              text="Remove Call"
              className="secondary"
              [onClick]="getRemoveInnerMethodCallFunction(i)">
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


  /* ----------------------- Parameters ------------------------ */
  addParameter = () => {
    this.methodData.parameters.push({
      parameterName: '',
      referenceTypeName: ''
    });
  }

  getRemoveParameterFunction(index: number) {
    return () => this.removeParameter(index);
  }

  removeParameter(index: number) {
    this.methodData.parameters.splice(index, 1);
  }

  onParameterNameChange(index: number, value: string) {
    this.methodData.parameters[index].parameterName = value;
  }

  onParameterReferenceTypeChange(index: number, value: string) {
    this.methodData.parameters[index].referenceTypeName = value;
  }

  /* ----------------------- Local Variables ------------------------ */
  addLocalVariable = () => {
    this.methodData.localVariables.push({
      localVariableName: '',
      referenceTypeName: '',
      instanceTypeName: ''
    });
  }

  getRemoveLocalVariableFunction(index: number) {
    return () => this.removeLocalVariable(index);
  }

  removeLocalVariable(index: number) {
    this.methodData.localVariables.splice(index, 1);
  }

  onLocalVariableNameChange(index: number, value: string) {
    this.methodData.localVariables[index].localVariableName = value;
  }

  onLocalReferenceTypeNameChange(index: number, value: string) {
    this.methodData.localVariables[index].referenceTypeName = value;
  }

  onLocalInstanceTypeNameChange(index: number, value: string) {
    this.methodData.localVariables[index].instanceTypeName = value;
  }

  /* ----------------------- Inner Method Calls ------------------------ */
  addInnerMethodCall = () => {
    this.methodData.innerMethodCalls.push({
      innerMethodId: 0,
      callerName: '',
      parameterInstances: []
    });
  }

  getRemoveInnerMethodCallFunction(index: number) {
    return () => this.removeInnerMethodCall(index);
  }

  removeInnerMethodCall(index: number) {
    this.methodData.innerMethodCalls.splice(index, 1);
  }

  onInnerMethodIdChange(index: number, value: string) {
    const num = parseInt(value, 10);
    if (!isNaN(num)) {
      this.methodData.innerMethodCalls[index].innerMethodId = num;
    }
  }

  onCallerNameChange(index: number, value: string) {
    this.methodData.innerMethodCalls[index].callerName = value;
  }

  /* -------- Parameter Instances inside Inner Calls ---------- */
  getAddParameterInstanceFunction(callIndex: number) {
    return () => this.addParameterInstance(callIndex);
  }

  addParameterInstance = (callIndex: number) => {
    this.methodData.innerMethodCalls[callIndex].parameterInstances.push({
      parameterName: '',
      instanceTypeName: ''
    });
  }

  getRemoveParameterInstanceFunction(callIndex: number, paramIndex: number) {
    return () => this.removeParameterInstance(callIndex, paramIndex);
  }

  removeParameterInstance(callIndex: number, paramIndex: number) {
    this.methodData.innerMethodCalls[callIndex].parameterInstances.splice(paramIndex, 1);
  }

  onParameterInstanceNameChange(callIndex: number, paramIndex: number, value: string) {
    this.methodData.innerMethodCalls[callIndex].parameterInstances[paramIndex].parameterName = value;
  }

  onInstanceTypeNameChange(callIndex: number, paramIndex: number, value: string) {
    this.methodData.innerMethodCalls[callIndex].parameterInstances[paramIndex].instanceTypeName = value;
  }

} 