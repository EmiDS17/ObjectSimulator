import { Component, EventEmitter, Input, Output, OnInit, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { AttributeEditModel } from '../../../backend/services/class/models/attribute-edit-model';

@Component({
  selector: 'app-attribute-editor',
  standalone: true,
  imports: [CommonModule, InputComponent],
  template: `
    <!-- Modal Overlay -->
    <div class="overlay" *ngIf="show"></div>

    <!-- Edit Attribute Modal -->
    <dialog class="modal" [open]="show">
      <h5>Edit Attribute</h5>
      <div class="modal-content">
        <app-input 
          label="Name"
          type="text"
          [value]="attributeData.name"
          (valueChange)="onNameChange($event)">
        </app-input>
        <app-input 
          label="Type"
          type="text"
          [value]="attributeData.simulatedType"
          (valueChange)="onTypeChange($event)">
        </app-input>
        <app-input 
          label="Access Type"
          type="number"
          [value]="attributeData.accessType.toString()"
          (valueChange)="onAccessTypeChange($event)">
        </app-input>
      </div>
      <nav class="right-align no-space">
        <button class="transparent link" (click)="onCancel()">Cancel</button>
        <button class="transparent link" (click)="onConfirm()" [disabled]="isLoading">Confirm</button>
      </nav>
    </dialog>
  `,
  styleUrls: ['./attribute-editor.component.css']
})
export class AttributeEditorComponent implements OnInit, OnChanges {
  @Input() show: boolean = false;
  @Input() isLoading: boolean = false;
  @Input() attribute: any;
  @Output() cancel = new EventEmitter<void>();
  @Output() confirm = new EventEmitter<AttributeEditModel>();

  attributeData: AttributeEditModel = {
    id: 0,
    name: '',
    simulatedType: '',
    accessType: 0
  };

  ngOnInit() {
    this.setAttributeData();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['attribute'] && this.attribute) {
      this.setAttributeData();
    }
  }

  setAttributeData() {
    if (this.attribute) {
      this.attributeData = {
        id: this.attribute.id,
        name: this.attribute.name,
        simulatedType: this.attribute.simulatedType.name,
        accessType: this.attribute.accessType
      };
    }
  }

  onCancel() {
    this.cancel.emit();
  }

  onConfirm() {
    this.attributeData.id = this.attribute.id;
    this.confirm.emit(this.attributeData);
  }

  onNameChange(value: string) {
    this.attributeData.name = value;
  }

  onTypeChange(value: string) {
    this.attributeData.simulatedType = value;
  }

  onAccessTypeChange(value: string) {
    const numValue = parseInt(value, 10);
    if (!isNaN(numValue)) {
      this.attributeData.accessType = numValue;
    }
  }
} 