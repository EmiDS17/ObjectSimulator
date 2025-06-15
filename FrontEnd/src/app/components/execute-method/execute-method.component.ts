import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { ClassService } from '../../../backend/services/class/class.service';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';

@Component({
  selector: 'app-execute-method',
  standalone: true,
  imports: [CommonModule, RouterModule, InputComponent, ButtonComponent, AlertComponent],
  template: `
    <div class="container">
      <div class="header">
        <h2 class="large-text">Execute Method</h2>
        <p class="medium-text">Execute a method from a class instance</p>
      </div>

      <div class="form-container">
        <!-- Reference Class ID Input -->
        <app-input 
          label="Reference Class ID"
          type="number"
          [value]="referenceClassId.toString()"
          [error]="errors.referenceClassId"
          (valueChange)="onReferenceClassIdChange($event)">
        </app-input>

        <!-- Instance Class ID Input -->
        <app-input 
          label="Instance Class ID"
          type="number"
          [value]="instanceClassId.toString()"
          [error]="errors.instanceClassId"
          (valueChange)="onInstanceClassIdChange($event)">
        </app-input>

        <!-- Method ID Input -->
        <app-input 
          label="Method ID"
          type="number"
          [value]="methodId.toString()"
          [error]="errors.methodId"
          (valueChange)="onMethodIdChange($event)">
        </app-input>

        <!-- Action Buttons -->
        <div class="actions">
          <app-button 
            text="Execute Method"
            className="primary"
            [onClick]="executeMethod"
            [disabled]="isLoading">
            <i>play_arrow</i>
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
      *ngIf="message"
      [show]="true"
      [type]="messageType"
      [title]="messageType === 'success' ? 'Success' : 'Error'"
      [message]="message"
      (close)="message = ''">
    </app-alert>
  `,
  styleUrls: ['./execute-method.component.css']
})
export class ExecuteMethodComponent implements OnInit {
  referenceClassId: number = 0;
  instanceClassId: number = 0;
  methodId: number = 0;
  
  errors = {
    referenceClassId: null as string | null,
    instanceClassId: null as string | null,
    methodId: null as string | null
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
    // Si se proporciona el ID de la clase de referencia en la URL
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      const numericId = parseInt(id, 10);
      if (!isNaN(numericId)) {
        this.referenceClassId = numericId;
      }
    }
  }

  onReferenceClassIdChange(value: string) {
    const numValue = parseInt(value);
    if (!isNaN(numValue)) {
      this.referenceClassId = numValue;
      this.clearError('referenceClassId');
    }
  }

  onInstanceClassIdChange(value: string) {
    const numValue = parseInt(value);
    if (!isNaN(numValue)) {
      this.instanceClassId = numValue;
      this.clearError('instanceClassId');
    }
  }

  onMethodIdChange(value: string) {
    const numValue = parseInt(value);
    if (!isNaN(numValue)) {
      this.methodId = numValue;
      this.clearError('methodId');
    }
  }

  executeMethod = () => {
    if (this.validateForm()) {
      this.isLoading = true;
      this.message = '';

      const executionData = {
        objectId: this.instanceClassId,
        methodId: this.methodId
      };

      this.classService.executeMethod(this.referenceClassId, executionData).subscribe({
        next: (response) => {
          this.showMessage('Method executed successfully!', 'success');
          console.log('Method execution response:', response);
        },
        error: (error) => {
          console.error('Error executing method:', error);
          if (error.error && error.error.message) {
            this.showMessage(error.error.message, 'error');
          } else if (error.error && error.error.details) {
            this.showMessage(error.error.details, 'error');
          } else {
            this.showMessage(JSON.stringify(error.error), 'error');
          }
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

    if (!this.referenceClassId || this.referenceClassId <= 0) {
      this.errors.referenceClassId = 'Reference Class ID is required and must be greater than 0';
      isValid = false;
    }

    if (!this.instanceClassId || this.instanceClassId <= 0) {
      this.errors.instanceClassId = 'Instance Class ID is required and must be greater than 0';
      isValid = false;
    }

    if (!this.methodId || this.methodId <= 0) {
      this.errors.methodId = 'Method ID is required and must be greater than 0';
      isValid = false;
    }

    return isValid;
  }

  private clearError(field: keyof typeof this.errors) {
    this.errors[field] = null;
  }

  private clearAllErrors() {
    this.errors = {
      referenceClassId: null,
      instanceClassId: null,
      methodId: null
    };
  }

  private showMessage(text: string, type: 'success' | 'error') {
    this.message = text;
    this.messageType = type;
  }
} 