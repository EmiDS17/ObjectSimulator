import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';
import { InterfaceService } from '../../../backend/services/interface/interface.service';
import { InterfaceCreateModel, InterfaceMethodModel, InterfaceParameterModel } from '../../../backend/services/interface/models/interface-create-model';

@Component({
  selector: 'app-create-interface',
  standalone: true,
  imports: [CommonModule, InputComponent, ButtonComponent, AlertComponent],
  template: `
    <div class="container">
      <div class="header">
        <h2 class="large-text">Create New Interface</h2>
        <p class="medium-text">Fill out the form below to create a new interface definition</p>
      </div>
      
      <div class="form-container">
        <!-- Interface Name Input -->
        <app-input 
          label="Interface Name"
          type="text"
          [value]="interfaceData.name"
          [error]="errors.name"
          (valueChange)="onNameChange($event)">
        </app-input>

        <!-- Namespace Name Input -->
        <app-input 
          label="Namespace Name"
          type="text"
          [value]="interfaceData.namespaceName"
          [error]="errors.namespaceName"
          placeholder="Enter namespace name"
          (valueChange)="onNamespaceNameChange($event)">
        </app-input>

        <!-- Methods Section -->
        <div class="section">
          <h3>Methods</h3>
          <div class="list-container">
            <div *ngFor="let method of interfaceData.methods; let i = index" class="method-container">
              <!-- Method Basic Info -->
              <div class="method-header">
                <div class="list-item">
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
                  <button class="remove-button" (click)="removeMethod(i)">
                    <i>delete</i>
                  </button>
                </div>
              </div>
              
              <!-- Parameters Section -->
              <div class="parameters-section">
                <h4>Parameters</h4>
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
                    placeholder="e.g., string, int, MyClass"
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
            text="Save Interface"
            className="primary"
            [onClick]="saveInterface"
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
  styleUrls: ['./create-interface.component.css']
})
export class CreateInterfaceComponent implements OnInit {
  interfaceData: InterfaceCreateModel = {
    name: '',
    namespaceName: '',
    methods: []
  };
  
  errors = {
    name: null as string | null,
    namespaceName: null as string | null,
    methods: [] as Array<{
      methodName: string | null,
      returnTypeName: string | null,
      parameters: Array<{
        parameterName: string | null,
        referenceTypeName: string | null
      }>
    }>
  };

  message: string = '';
  messageType: 'success' | 'error' = 'success';
  isLoading: boolean = false;

  constructor(
    private interfaceService: InterfaceService,
    private router: Router
  ) {}

  ngOnInit() {
    console.log('CreateInterfaceComponent loaded');
  }

  onNameChange(value: string) {
    this.interfaceData.name = value;
    this.clearError('name');
  }

  onNamespaceNameChange(value: string) {
    this.interfaceData.namespaceName = value;
    this.clearError('namespaceName');
  }

  addMethod() {
    const newMethod: InterfaceMethodModel = {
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
      parameters: []
    });
  }

  removeMethod(index: number) {
    this.interfaceData.methods.splice(index, 1);
    this.errors.methods.splice(index, 1);
  }

  onMethodNameChange(methodIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].methodName = value;
    if (this.errors.methods[methodIndex]) {
      this.errors.methods[methodIndex].methodName = null;
    }
  }

  onMethodReturnTypeChange(methodIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].returnTypeName = value;
    if (this.errors.methods[methodIndex]) {
      this.errors.methods[methodIndex].returnTypeName = null;
    }
  }

  // Parameters methods
  addParameter(methodIndex: number) {
    const newParameter: InterfaceParameterModel = {
      parameterName: '',
      referenceTypeName: ''
    };
    this.interfaceData.methods[methodIndex].parameters.push(newParameter);
    this.errors.methods[methodIndex].parameters.push({
      parameterName: null,
      referenceTypeName: null
    });
  }

  removeParameter(methodIndex: number, paramIndex: number) {
    this.interfaceData.methods[methodIndex].parameters.splice(paramIndex, 1);
    this.errors.methods[methodIndex].parameters.splice(paramIndex, 1);
  }

  onParameterNameChange(methodIndex: number, paramIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].parameters[paramIndex].parameterName = value;
    if (this.errors.methods[methodIndex]?.parameters[paramIndex]) {
      this.errors.methods[methodIndex].parameters[paramIndex].parameterName = null;
    }
  }

  onParameterTypeChange(methodIndex: number, paramIndex: number, value: string) {
    this.interfaceData.methods[methodIndex].parameters[paramIndex].referenceTypeName = value;
    if (this.errors.methods[methodIndex]?.parameters[paramIndex]) {
      this.errors.methods[methodIndex].parameters[paramIndex].referenceTypeName = null;
    }
  }

  saveInterface = () => {
    if (this.validateForm()) {
      this.isLoading = true;
      this.message = '';

      this.interfaceService.createInterface(this.interfaceData).subscribe({
        next: () => {
          this.isLoading = false;
          this.showMessage('Interface created successfully!', 'success');
          setTimeout(() => {
            this.router.navigate(['/class-list']);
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

  clearForm = () => {
    this.clearFormData();
    this.clearAllErrors();
    this.message = '';
  }

  private validateForm(): boolean {
    this.clearAllErrors();
    let isValid = true;

    if (!this.interfaceData.name || this.interfaceData.name.trim().length === 0) {
      this.errors.name = 'Interface name is required';
      isValid = false;
    } else if (this.interfaceData.name.trim().length < 2) {
      this.errors.name = 'Interface name must be at least 2 characters';
      isValid = false;
    }

    if (!this.interfaceData.namespaceName || this.interfaceData.namespaceName.trim().length === 0) {
      this.errors.namespaceName = 'Namespace name is required';
      isValid = false;
    } else if (this.interfaceData.namespaceName.trim().length < 2) {
      this.errors.namespaceName = 'Namespace name must be at least 2 characters';
      isValid = false;
    }

    // Validate methods
    this.interfaceData.methods.forEach((method, methodIndex) => {
      if (!this.errors.methods[methodIndex]) {
        this.errors.methods[methodIndex] = {
          methodName: null,
          returnTypeName: null,
          parameters: []
        };
      }

      if (!method.methodName || method.methodName.trim().length === 0) {
        this.errors.methods[methodIndex].methodName = 'Method name is required';
        isValid = false;
      }

      if (!method.returnTypeName || method.returnTypeName.trim().length === 0) {
        this.errors.methods[methodIndex].returnTypeName = 'Return type is required';
        isValid = false;
      }

      // Validate parameters
      method.parameters.forEach((param, paramIndex) => {
        if (!this.errors.methods[methodIndex].parameters[paramIndex]) {
          this.errors.methods[methodIndex].parameters[paramIndex] = {
            parameterName: null,
            referenceTypeName: null
          };
        }

        if (!param.parameterName || param.parameterName.trim().length === 0) {
          this.errors.methods[methodIndex].parameters[paramIndex].parameterName = 'Parameter name is required';
          isValid = false;
        }

        if (!param.referenceTypeName || param.referenceTypeName.trim().length === 0) {
          this.errors.methods[methodIndex].parameters[paramIndex].referenceTypeName = 'Reference type is required';
          isValid = false;
        }
      });
    });

    return isValid;
  }

  private clearFormData() {
    this.interfaceData = {
      name: '',
      namespaceName: '',
      methods: []
    };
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
      name: null,
      namespaceName: null,
      methods: []
    };
  }

  private showMessage(text: string, type: 'success' | 'error') {
    this.message = text;
    this.messageType = type;
  }
} 