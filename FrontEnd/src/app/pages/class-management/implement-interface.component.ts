import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { InputComponent } from '../../Oldcomponents/input/input.component';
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
  imports: [CommonModule, RouterModule, InputComponent, ButtonComponent, AlertComponent],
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
} 