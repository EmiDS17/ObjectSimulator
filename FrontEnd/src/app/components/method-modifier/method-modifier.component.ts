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
          label="Variable Type"
          type="text"
          [value]="variableData.simulatedTypeName"
          (valueChange)="onVariableTypeChange($event)">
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
          label="Caller Name"
          type="text"
          [value]="innerMethodData.callerName"
          (valueChange)="onInnerMethodCallerChange($event)">
        </app-input>
        <app-input 
          label="Inner Method ID"
          type="number"
          [value]="innerMethodData.innerMethodId.toString()"
          (valueChange)="onInnerMethodIdChange($event)">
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
    simulatedTypeName: ''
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

  onVariableTypeChange(value: string) {
    this.variableData.simulatedTypeName = value;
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