import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { DropdownComponent } from '../../Oldcomponents/dropdown/dropdown.component';
import { CheckboxComponent } from '../../Oldcomponents/checkbox/checkbox.component';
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
  imports: [
    CommonModule,
    RouterModule,
    InputComponent,
    DropdownComponent,
    CheckboxComponent,
    ButtonComponent,
    AlertComponent
  ],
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
        <div class="methods-section">
          <h4>Methods</h4>
          <app-button 
            text="Add Method"
            className="primary"
            [onClick]="addMethod">
            <i>add</i>
          </app-button>

          <div *ngFor="let m of interfaceData.methods; let mi = index" class="method-card">
            <!-- Basic Method Info -->
            <app-input 
              label="Method Name"
              type="text"
              [value]="m.methodName"
              (valueChange)="onMethodNameChange(mi, $event)">
            </app-input>

            <app-input 
              label="Return Type"
              type="text"
              [value]="m.returnTypeName"
              (valueChange)="onMethodReturnTypeChange(mi, $event)">
            </app-input>

            <app-dropdown 
              label="Access Type"
              [options]="accessTypeOptions"
              [value]="m.accessTypeName"
              (valueChange)="onMethodAccessTypeChange(mi, $event)">
            </app-dropdown>

            <!-- Modifiers -->
            <div class="checkbox-grid">
              <app-checkbox label="Abstract" [value]="m.isAbstract" (valueChange)="onMethodModifierChange(mi, 'isAbstract', $event)"></app-checkbox>
              <app-checkbox label="Sealed" [value]="m.isSealed" (valueChange)="onMethodModifierChange(mi, 'isSealed', $event)"></app-checkbox>
              <app-checkbox label="Static" [value]="m.isStatic" (valueChange)="onMethodModifierChange(mi, 'isStatic', $event)"></app-checkbox>
              <app-checkbox label="Virtual" [value]="m.isVirtual" (valueChange)="onMethodModifierChange(mi, 'isVirtual', $event)"></app-checkbox>
              <app-checkbox label="Override" [value]="m.isOverride" (valueChange)="onMethodModifierChange(mi, 'isOverride', $event)"></app-checkbox>
            </div>

            <!-- Parameters -->
            <div class="method-parameters">
              <h5>Parameters</h5>
              <app-button text="Add Parameter" className="secondary" [onClick]="getAddParameterFunction(mi)"><i>add</i></app-button>

              <div *ngFor="let p of m.parameters; let pi = index" class="parameter-row">
                <app-input label="Parameter Name" type="text" [value]="p.parameterName" (valueChange)="onParameterNameChange(mi, pi, $event)"></app-input>
                <app-input label="Reference Type" type="text" [value]="p.referenceTypeName" (valueChange)="onParameterRefTypeChange(mi, pi, $event)"></app-input>
                <app-button text="Remove" className="tertiary" [onClick]="getRemoveParameterFunction(mi, pi)"><i>delete</i></app-button>
              </div>
            </div>

            <app-button text="Remove Method" className="danger" [onClick]="getRemoveMethodFunction(mi)"><i>delete</i></app-button>
          </div>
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

  /* ---------------- Methods management ----------------- */

  addMethod = () => {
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
  }

  getRemoveMethodFunction(index: number) {
    return () => this.interfaceData.methods.splice(index, 1);
  }

  onMethodNameChange(index: number, value: string) {
    this.interfaceData.methods[index].methodName = value;
  }

  onMethodReturnTypeChange(index: number, value: string) {
    this.interfaceData.methods[index].returnTypeName = value;
  }

  onMethodAccessTypeChange(index: number, value: string) {
    this.interfaceData.methods[index].accessTypeName = value;
  }

  onMethodModifierChange(index: number, modifier: keyof ImplementInterfaceMethodModel, value: boolean) {
    (this.interfaceData.methods[index] as any)[modifier] = value;
  }

  /* --------- Parameters inside a method --------- */
  getAddParameterFunction(methodIndex: number) {
    return () => this.addParameter(methodIndex);
  }

  addParameter(methodIndex: number) {
    this.interfaceData.methods[methodIndex].parameters.push({
      parameterName: '',
      referenceTypeName: ''
    });
  }

  getRemoveParameterFunction(methodIdx: number, paramIdx: number) {
    return () => this.removeParameter(methodIdx, paramIdx);
  }

  removeParameter(methodIdx: number, paramIdx: number) {
    this.interfaceData.methods[methodIdx].parameters.splice(paramIdx, 1);
  }

  onParameterNameChange(methodIdx: number, paramIdx: number, value: string) {
    this.interfaceData.methods[methodIdx].parameters[paramIdx].parameterName = value;
  }

  onParameterRefTypeChange(methodIdx: number, paramIdx: number, value: string) {
    this.interfaceData.methods[methodIdx].parameters[paramIdx].referenceTypeName = value;
  }
} 