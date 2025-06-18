import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { DropdownComponent } from '../../Oldcomponents/dropdown/dropdown.component';
import { ModalComponent } from '../../components/shared/modal/modal.component';
import { ExecutionService, MethodExecutionRequest, Transformer, ParameterInstance } from '../../../backend/services/execution/execution.service';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';

@Component({
  selector: 'app-execute-method',
  standalone: true,
  imports: [CommonModule, RouterModule, InputComponent, ButtonComponent, DropdownComponent, ModalComponent, AlertComponent],
  template: `
    <div class="container">
      <div class="header">
        <h2 class="large-text">Execute Method</h2>
        <p class="medium-text">Execute a method from a class instance</p>
      </div>

      <div class="form-container">
        <!-- Type ID Input -->
        <app-input 
          label="Type ID"
          type="number"
          [value]="typeId.toString()"
          [error]="errors.typeId"
          (valueChange)="onTypeIdChange($event)">
        </app-input>

        <!-- Object ID Input -->
        <app-input 
          label="Object ID"
          type="number"
          [value]="objectId.toString()"
          [error]="errors.objectId"
          (valueChange)="onObjectIdChange($event)">
        </app-input>

        <!-- Method ID Input -->
        <app-input 
          label="Method ID"
          type="number"
          [value]="methodId.toString()"
          [error]="errors.methodId"
          (valueChange)="onMethodIdChange($event)">
        </app-input>

        <!-- API Key Input -->
        <app-input 
          label="API Key"
          type="text"
          [value]="apiKey"
          [error]="errors.apiKey"
          (valueChange)="onApiKeyChange($event)">
        </app-input>

        <!-- Transformer Dropdown -->
        <app-dropdown
          label="Transformer"
          [options]="transformerOptions"
          [value]="selectedTransformer"
          [error]="errors.transformer"
          placeholder="Select a transformer"
          emptyMessage="No transformers available"
          (valueChange)="onTransformerChange($event)">
        </app-dropdown>

        <!-- Parameter Instances Section -->
        <div class="parameter-section">
          <h3>Parameter Instances</h3>
          <div *ngFor="let param of parameterInstances; let i = index" class="parameter-row">
            <app-input 
              [label]="'Parameter Name ' + (i + 1)"
              type="text"
              [value]="param.parameterName"
              (valueChange)="onParameterNameChange(i, $event)">
            </app-input>
            <app-input 
              [label]="'Instance Type Name ' + (i + 1)"
              type="text"
              [value]="param.instanceTypeName"
              (valueChange)="onInstanceTypeNameChange(i, $event)">
            </app-input>
            <app-button 
              text="Remove"
              className="danger"
              [onClick]="getRemoveParameterFunction(i)"
              [disabled]="isLoading">
              <i>delete</i>
            </app-button>
          </div>
          <app-button 
            text="Add Parameter"
            className="secondary"
            [onClick]="addParameter"
            [disabled]="isLoading">
            <i>add</i>
          </app-button>
        </div>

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

    <!-- Result Modal -->
    <app-modal
      [isOpen]="showResultModal"
      [title]="'Method Execution Result'"
      [size]="'large'"
      [showFooter]="true"
      (modalClose)="closeResultModal()">
      
      <!-- Modal Content -->
      <div class="result-container">
        <div class="result-header">
          <h6>Execution Details</h6>
          <div class="execution-info">
            <span><strong>Type ID:</strong> {{ typeId }}</span>
            <span><strong>Object ID:</strong> {{ objectId }}</span>
            <span><strong>Method ID:</strong> {{ methodId }}</span>
            <span><strong>Transformer:</strong> {{ selectedTransformer }}</span>
          </div>
        </div>
        
        <div class="result-content">
          <h6>Result:</h6>
          <pre class="result-data">{{ getFormattedResult() }}</pre>
        </div>
      </div>

      <!-- Modal Footer -->
      <div slot="footer">
        <app-button 
          text="Close"
          className="primary"
          [onClick]="closeResultModal">
          <i>close</i>
        </app-button>
      </div>
    </app-modal>
  `,
  styleUrls: ['./execute-method.component.css']
})
export class ExecuteMethodComponent implements OnInit {
  typeId: number = 0;
  objectId: number = 0;
  methodId: number = 0;
  apiKey: string = '';
  selectedTransformer: string = '';
  parameterInstances: ParameterInstance[] = [];
  
  transformers: Transformer[] = [];
  transformerOptions: string[] = [];
  
  // Modal state
  showResultModal: boolean = false;
  executionResult: any = null;
  
  errors = {
    typeId: null as string | null,
    objectId: null as string | null,
    methodId: null as string | null,
    apiKey: null as string | null,
    transformer: null as string | null
  };

  message: string = '';
  messageType: 'success' | 'error' = 'success';
  isLoading: boolean = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private executionService: ExecutionService
  ) {}

  ngOnInit() {
    // Si se proporciona el ID del tipo en la URL
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      const numericId = parseInt(id, 10);
      if (!isNaN(numericId)) {
        this.typeId = numericId;
      }
    }
    
    // Cargar transformadores
    this.loadTransformers();
  }

  loadTransformers() {
    this.executionService.getTransformers().subscribe({
      next: (transformers) => {
        this.transformers = transformers;
        this.transformerOptions = transformers.map(t => t.name);
      },
      error: (error) => {
        console.error('Error loading transformers:', error);
        this.showMessage('Error loading transformers', 'error');
      }
    });
  }

  onTypeIdChange(value: string) {
    const numValue = parseInt(value);
    if (!isNaN(numValue)) {
      this.typeId = numValue;
      this.clearError('typeId');
    }
  }

  onObjectIdChange(value: string) {
    const numValue = parseInt(value);
    if (!isNaN(numValue)) {
      this.objectId = numValue;
      this.clearError('objectId');
    }
  }

  onMethodIdChange(value: string) {
    const numValue = parseInt(value);
    if (!isNaN(numValue)) {
      this.methodId = numValue;
      this.clearError('methodId');
    }
  }

  onApiKeyChange(value: string) {
    this.apiKey = value;
    this.clearError('apiKey');
  }

  onTransformerChange(value: string) {
    this.selectedTransformer = value;
    this.clearError('transformer');
  }

  addParameter = () => {
    this.parameterInstances.push({
      parameterName: '',
      instanceTypeName: ''
    });
  }

  removeParameter = (index: number) => {
    this.parameterInstances.splice(index, 1);
  }

  onParameterNameChange(index: number, value: string) {
    this.parameterInstances[index].parameterName = value;
  }

  onInstanceTypeNameChange(index: number, value: string) {
    this.parameterInstances[index].instanceTypeName = value;
  }

  executeMethod = () => {
    if (this.validateForm()) {
      this.isLoading = true;
      this.message = '';

      const executionData: MethodExecutionRequest = {
        objectId: this.objectId,
        methodId: this.methodId,
        parameterInstances: this.parameterInstances,
        transformerName: this.selectedTransformer
      };

      this.executionService.executeMethod(this.typeId, executionData, this.apiKey).subscribe({
        next: (response) => {
          this.executionResult = response;
          this.showResultModal = true;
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

          this.isLoading = false;

        },
        complete: () => {
          this.isLoading = false;
        }
      });
    }
  }

  closeResultModal = () => {
    this.showResultModal = false;
    this.executionResult = null;
  }

  navigateBack = () => {
    this.router.navigate(['/class-list']);
  }

  private validateForm(): boolean {
    this.clearAllErrors();
    let isValid = true;

    if (!this.typeId || this.typeId <= 0) {
      this.errors.typeId = 'Type ID is required and must be greater than 0';
      isValid = false;
    }

    if (!this.objectId || this.objectId <= 0) {
      this.errors.objectId = 'Object ID is required and must be greater than 0';
      isValid = false;
    }

    if (!this.methodId || this.methodId <= 0) {
      this.errors.methodId = 'Method ID is required and must be greater than 0';
      isValid = false;
    }

    if (!this.apiKey.trim()) {
      this.errors.apiKey = 'API Key is required';
      isValid = false;
    }

    if (!this.selectedTransformer) {
      this.errors.transformer = 'Transformer selection is required';
      isValid = false;
    }

    return isValid;
  }

  private clearError(field: keyof typeof this.errors) {
    this.errors[field] = null;
  }

  private clearAllErrors() {
    this.errors = {
      typeId: null,
      objectId: null,
      methodId: null,
      apiKey: null,
      transformer: null
    };
  }

  getFormattedResult(): string {
    if (!this.executionResult) {
      return 'No result available';
    }
    
    // Si la respuesta tiene un campo "result", mostrar solo ese
    if (this.executionResult.result !== undefined) {
      return this.executionResult.result;
    }
    
    // Si no, mostrar toda la respuesta formateada
    return JSON.stringify(this.executionResult, null, 2);
  }

  getRemoveParameterFunction(index: number) {
    return () => this.removeParameter(index);
  }

  private showMessage(text: string, type: 'success' | 'error') {
    this.message = text;
    this.messageType = type;
  }
} 