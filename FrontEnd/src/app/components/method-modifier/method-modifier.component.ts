import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InputComponent } from '../../Oldcomponents/input/input.component';

@Component({
  selector: 'app-method-modifier',
  standalone: true,
  imports: [CommonModule, InputComponent],
  template: `
    <!-- Modal Overlay -->
    <div class="overlay" *ngIf="show"></div>

    <!-- Add Parameter Modal -->
    <dialog class="modal" [open]="show && type === 'parameter'">
      <h5>Add Parameter</h5>
      <div class="modal-content">
        <app-input 
          label="Parameter Name"
          type="text"
          [value]="parameterData.parameterName"
          (valueChange)="onParameterNameChange($event)">
        </app-input>
        <app-input 
          label="Parameter Type"
          type="text"
          [value]="parameterData.simulatedTypeName"
          placeholder="e.g., string, int, MyClass"
          (valueChange)="onParameterTypeChange($event)">
        </app-input>
      </div>
      <nav class="right-align no-space">
        <button class="transparent link" (click)="onCancel()">Cancel</button>
        <button class="transparent link" (click)="onConfirm()" [disabled]="isLoading">Confirm</button>
      </nav>
    </dialog>

    <!-- Add Variable Modal -->
    <dialog class="modal" [open]="show && type === 'variable'">
      <h5>Add Local Variable</h5>
      <div class="modal-content">
        <app-input 
          label="Variable Name"
          type="text"
          [value]="variableData.localVariableName"
          (valueChange)="onVariableNameChange($event)">
        </app-input>
        <app-input 
          label="Reference Type"
          type="text"
          [value]="variableData.referenceTypeName"
          placeholder="e.g., string, int, MyClass"
          (valueChange)="onVariableReferenceTypeChange($event)">
        </app-input>
        <app-input 
          label="Instance Type"
          type="text"
          [value]="variableData.instanceTypeName"
          placeholder="e.g., string, int, MyClass"
          (valueChange)="onVariableInstanceTypeChange($event)">
        </app-input>
      </div>
      <nav class="right-align no-space">
        <button class="transparent link" (click)="onCancel()">Cancel</button>
        <button class="transparent link" (click)="onConfirm()" [disabled]="isLoading">Confirm</button>
      </nav>
    </dialog>

    <!-- Add Inner Method Modal -->
    <dialog class="modal" [open]="show && type === 'innerMethod'">
      <h5>Add Inner Method</h5>
      <div class="modal-content">
        <app-input 
          label="Inner Method ID"
          type="number"
          [value]="innerMethodData.innerMethodId.toString()"
          (valueChange)="onInnerMethodIdChange($event)">
        </app-input>
        <app-input 
          label="Caller Name"
          type="text"
          [value]="innerMethodData.callerName"
          (valueChange)="onInnerMethodCallerChange($event)">
        </app-input>
      </div>
      <nav class="right-align no-space">
        <button class="transparent link" (click)="onCancel()">Cancel</button>
        <button class="transparent link" (click)="onConfirm()" [disabled]="isLoading">Confirm</button>
      </nav>
    </dialog>
  `,
  styleUrls: ['./method-modifier.component.css']
})
export class MethodModifierComponent {
  @Input() show: boolean = false;
  @Input() type: 'parameter' | 'variable' | 'innerMethod' | null = null;
  @Input() isLoading: boolean = false;
  @Output() cancel = new EventEmitter<void>();
  @Output() confirm = new EventEmitter<any>();

  parameterData = {
    parameterName: '',
    simulatedTypeName: ''
  };

  variableData = {
    localVariableName: '',
    referenceTypeName: '',
    instanceTypeName: ''
  };

  innerMethodData = {
    innerMethodId: 0,
    callerName: ''
  };

  onCancel() {
    this.cancel.emit();
  }

  onConfirm() {
    switch (this.type) {
      case 'parameter':
        this.confirm.emit(this.parameterData);
        break;
      case 'variable':
        this.confirm.emit(this.variableData);
        break;
      case 'innerMethod':
        this.confirm.emit(this.innerMethodData);
        break;
    }
  }

  onParameterNameChange(value: string) {
    this.parameterData.parameterName = value;
  }

  onParameterTypeChange(value: string) {
    this.parameterData.simulatedTypeName = value;
  }

  onVariableNameChange(value: string) {
    this.variableData.localVariableName = value;
  }

  onVariableReferenceTypeChange(value: string) {
    this.variableData.referenceTypeName = value;
  }

  onVariableInstanceTypeChange(value: string) {
    this.variableData.instanceTypeName = value;
  }

  onInnerMethodCallerChange(value: string) {
    this.innerMethodData.callerName = value;
  }

  onInnerMethodIdChange(value: string) {
    const numValue = parseInt(value);
    if (!isNaN(numValue)) {
      this.innerMethodData.innerMethodId = numValue;
    }
  }
} 