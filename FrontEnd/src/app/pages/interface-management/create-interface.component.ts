import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';
import { InterfaceService } from '../../../backend/services/interface/interface.service';

@Component({
  selector: 'app-create-interface',
  standalone: true,
  imports: [CommonModule, RouterModule, InputComponent, ButtonComponent, AlertComponent],
  template: `
    <div class="container">
      <div class="header">
        <h2 class="large-text">Create Interface</h2>
        <p class="medium-text">Add a new interface to your project</p>
      </div>
      
      <div class="form-container">
        <!-- Interface Name Input -->
        <app-input 
          label="Interface Name"
          type="text"
          [value]="interfaceData.name"
          [error]="errors.name"
          (valueChange)="onInterfaceNameChange($event)">
        </app-input>

        <!-- Namespace Name Input -->
        <app-input 
          label="Namespace Name"
          type="text"
          [value]="interfaceData.namespaceName"
          [error]="errors.namespaceName"
          (valueChange)="onNamespaceNameChange($event)">
        </app-input>

        <!-- Methods Section -->
        <div class="methods-section">
          <h3>Methods</h3>

          <div *ngFor="let method of interfaceData.methods; let i = index" class="method-card">
            <div class="method-header">
              <h4>Method {{ i + 1 }}</h4>
              <app-button 
                text="Remove"
                className="danger"
                [onClick]="getRemoveMethodFn(i)"
                [disabled]="isLoading">
                <i>delete</i>
              </app-button>
            </div>

            <!-- Method Name Input -->
            <app-input 
              [label]="'Method Name'"
              type="text"
              [value]="method.methodName"
              [error]="errors.methods?.[i]?.methodName ?? null"
              (valueChange)="onMethodNameChange(i, $event)">
            </app-input>

            <!-- Return Type Name Input -->
            <app-input 
              [label]="'Return Type Name'"
              type="text"
              [value]="method.returnTypeName"
              [error]="errors.methods?.[i]?.returnTypeName ?? null"
              (valueChange)="onReturnTypeNameChange(i, $event)">
            </app-input>

            <!-- Parameters Section -->
            <div class="parameters-section">
              <h5>Parameters</h5>
              <div *ngFor="let param of method.parameters; let j = index" class="parameter-row">
                <app-input 
                  [label]="'Parameter Name'"
                  type="text"
                  [value]="param.parameterName"
                  [error]="errors.methods?.[i]?.parameters?.[j]?.parameterName ?? null"
                  (valueChange)="onParameterNameChange(i, j, $event)">
                </app-input>

                <app-input 
                  [label]="'Reference Type Name'"
                  type="text"
                  [value]="param.referenceTypeName"
                  [error]="errors.methods?.[i]?.parameters?.[j]?.referenceTypeName ?? null"
                  (valueChange)="onReferenceTypeNameChange(i, j, $event)">
                </app-input>

                <app-button 
                  text="Remove"
                  className="danger"
                  [onClick]="getRemoveParameterFn(i, j)"
                  [disabled]="isLoading">
                  <i>delete</i>
                </app-button>
              </div>

              <app-button 
                text="Add Parameter"
                className="secondary"
                [onClick]="getAddParameterFn(i)"
                [disabled]="isLoading">
                <i>add</i>
              </app-button>
            </div>
          </div>

          <!-- Add Method Button -->
          <app-button 
            text="Add Method"
            className="secondary"
            [onClick]="addMethod"
            [disabled]="isLoading">
            <i>add</i>
          </app-button>
        </div>

        <!-- Action Buttons -->
        <div class="actions">
          <app-button 
            text="Create Interface"
            className="primary"
            [onClick]="createInterface"
            [disabled]="isLoading">
            <i>api</i>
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
  styleUrls: ['./create-interface.component.css']
})
export class CreateInterfaceComponent implements OnInit {
  interfaceData: any = {
    name: '',
    namespaceName: '',
    methods: [] as any[]
  };
  
  errors: any = {
    name: null as string | null,
    namespaceName: null as string | null,
    methods: [] as any[]
  };

  message: string = '';
  messageType: 'success' | 'error' = 'success';
  isLoading: boolean = false;

  constructor(
    private router: Router,
    private interfaceService: InterfaceService
  ) {}

  ngOnInit() {}

  onInterfaceNameChange(value: string) {
    this.interfaceData.name = value;
    this.clearError('name');
  }

  onNamespaceNameChange(value: string) {
    this.interfaceData.namespaceName = value;
    this.clearError('namespaceName');
  }

  createInterface = () => {
    if (this.validateForm()) {
      this.isLoading = true;
      this.message = '';

      this.interfaceService.createInterface(this.interfaceData).subscribe({
        next: () => {
          this.isLoading = false;
          this.showMessage('Interface created successfully!', 'success');
          setTimeout(() => {
            this.router.navigate(['/interface-list']);
          }, 1500);
        },
        error: (error) => {
          this.isLoading = false;
          this.showMessage(error.error?.message || 'An error occurred while creating the interface', 'error');
          console.error('Error creating interface:', error);
        }
      });
    }
  }

  navigateBack = () => {
    this.router.navigate(['/interface-list']);
  }

  private validateForm(): boolean {
    this.clearAllErrors();
    let isValid = true;

    if (!this.interfaceData.name || this.interfaceData.name.trim().length === 0) {
      this.errors.name = 'Interface name is required';
      isValid = false;
    }

    if (!this.interfaceData.namespaceName || this.interfaceData.namespaceName.trim().length === 0) {
      this.errors.namespaceName = 'Namespace name is required';
      isValid = false;
    }

    // Validate methods
    this.interfaceData.methods.forEach((method: any, i: number) => {
      if (!method.methodName || method.methodName.trim().length === 0) {
        this.setMethodError(i, 'methodName', 'Method name is required');
        isValid = false;
      }

      if (!method.returnTypeName || method.returnTypeName.trim().length === 0) {
        this.setMethodError(i, 'returnTypeName', 'Return type name is required');
        isValid = false;
      }

      // Validate parameters
      method.parameters.forEach((param: any, j: number) => {
        if (!param.parameterName || param.parameterName.trim().length === 0) {
          this.setParameterError(i, j, 'parameterName', 'Parameter name is required');
          isValid = false;
        }
        if (!param.referenceTypeName || param.referenceTypeName.trim().length === 0) {
          this.setParameterError(i, j, 'referenceTypeName', 'Reference type name is required');
          isValid = false;
        }
      });
    });

    return isValid;
  }

  private clearError(field: keyof typeof this.errors) {
    this.errors[field] = null;
  }

  private clearAllErrors() {
    this.errors = {
      name: null,
      namespaceName: null,
      methods: []
    };
  }

  private showMessage(text: string, type: 'success' | 'error') {
    this.message = text;
    this.messageType = type;
  }

  // Nuevos métodos y lógica añadidos para manejar métodos y parámetros #######################
  addMethod = () => {
    this.interfaceData.methods.push({
      methodName: '',
      returnTypeName: '',
      parameters: [] as any[]
    });
    this.errors.methods.push({ methodName: null, returnTypeName: null, parameters: [] });
  }

  getRemoveMethodFn(index: number) {
    return () => this.removeMethod(index);
  }

  removeMethod = (index: number) => {
    this.interfaceData.methods.splice(index, 1);
    this.errors.methods.splice(index, 1);
  }

  // Parameter handlers ---------------------------------------------------
  getAddParameterFn(methodIndex: number) {
    return () => this.addParameter(methodIndex);
  }

  addParameter = (methodIndex: number) => {
    this.interfaceData.methods[methodIndex].parameters.push({
      parameterName: '',
      referenceTypeName: ''
    });
    const methodErrors = this.errors.methods[methodIndex];
    if (methodErrors) {
      if (!methodErrors.parameters) methodErrors.parameters = [];
      methodErrors.parameters.push({ parameterName: null, referenceTypeName: null });
    }
  }

  getRemoveParameterFn(methodIndex: number, paramIndex: number) {
    return () => this.removeParameter(methodIndex, paramIndex);
  }

  removeParameter = (methodIndex: number, paramIndex: number) => {
    this.interfaceData.methods[methodIndex].parameters.splice(paramIndex, 1);
    this.errors.methods[methodIndex]?.parameters?.splice(paramIndex, 1);
  }

  // Change handlers ------------------------------------------------------
  onMethodNameChange(index: number, value: string) {
    this.interfaceData.methods[index].methodName = value;
    if (this.errors.methods[index]) {
      this.errors.methods[index].methodName = null;
    }
  }

  onReturnTypeNameChange(index: number, value: string) {
    this.interfaceData.methods[index].returnTypeName = value;
    if (this.errors.methods[index]) {
      this.errors.methods[index].returnTypeName = null;
    }
  }

  onParameterNameChange(methodIndex: number, paramIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].parameters[paramIndex].parameterName = value;
    if (this.errors.methods[methodIndex]?.parameters?.[paramIndex]) {
      this.errors.methods[methodIndex].parameters[paramIndex].parameterName = null;
    }
  }

  onReferenceTypeNameChange(methodIndex: number, paramIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].parameters[paramIndex].referenceTypeName = value;
    if (this.errors.methods[methodIndex]?.parameters?.[paramIndex]) {
      this.errors.methods[methodIndex].parameters[paramIndex].referenceTypeName = null;
    }
  }

  // Override validateForm ------------------------------------------------
  private setMethodError(methodIndex: number, field: 'methodName' | 'returnTypeName', message: string) {
    if (!this.errors.methods[methodIndex]) {
      this.errors.methods[methodIndex] = { methodName: null, returnTypeName: null, parameters: [] };
    }
    this.errors.methods[methodIndex][field] = message;
  }

  private setParameterError(methodIndex: number, paramIndex: number, field: 'parameterName' | 'referenceTypeName', message: string) {
    if (!this.errors.methods[methodIndex]) {
      this.errors.methods[methodIndex] = { methodName: null, returnTypeName: null, parameters: [] };
    }
    const paramsErrors = this.errors.methods[methodIndex].parameters;
    while (paramsErrors.length <= paramIndex) {
      paramsErrors.push({ parameterName: null, referenceTypeName: null });
    }
    paramsErrors[paramIndex][field] = message;
  }
  // ######################################################################
} 