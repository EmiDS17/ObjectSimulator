import { Component, EventEmitter, Input, Output, OnInit, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InputComponent } from '../../Oldcomponents/input/input.component';
import { CheckboxComponent } from '../../Oldcomponents/checkbox/checkbox.component';
import { DropdownComponent } from '../../Oldcomponents/dropdown/dropdown.component';
import { AttributeEditModel } from '../../../backend/services/attribute/models/attribute-edit-model';

@Component({
  selector: 'app-attribute-editor',
  standalone: true,
  imports: [CommonModule, InputComponent, CheckboxComponent, DropdownComponent],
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
          label="Reference Type"
          type="text"
          [value]="attributeData.referenceType"
          placeholder="e.g., string, int, MyClass"
          (valueChange)="onReferenceTypeChange($event)">
        </app-input>
        
        <app-input 
          label="Instance Type"
          type="text"
          [value]="attributeData.instanceType"
          placeholder="e.g., string, int, MyClass"
          (valueChange)="onInstanceTypeChange($event)">
        </app-input>
        
        <app-dropdown
          label="Access Type"
          [options]="accessTypeOptions"
          [value]="getAccessTypeText(attributeData.accessType)"
          (valueChange)="onAccessTypeChange($event)">
        </app-dropdown>
        
        <app-checkbox 
          label="Static Attribute"
          [value]="attributeData.isStatic"
          (valueChange)="onStaticChange($event)">
        </app-checkbox>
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
    isStatic: false,
    accessType: 1,
    referenceType: '',
    instanceType: ''
  };

  accessTypeOptions = ['public', 'private', 'protected'];
  accessTypeMap = {
    'public': 1,
    'private': 2,
    'protected': 3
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
        isStatic: this.attribute.isStatic,
        accessType: this.attribute.accessType,
        referenceType: this.attribute.referenceType.name,
        instanceType: this.attribute.instanceType.name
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

  onReferenceTypeChange(value: string) {
    this.attributeData.referenceType = value;
  }

  onInstanceTypeChange(value: string) {
    this.attributeData.instanceType = value;
  }

  onAccessTypeChange(value: string) {
    this.attributeData.accessType = this.accessTypeMap[value as keyof typeof this.accessTypeMap];
  }

  onStaticChange(value: boolean) {
    this.attributeData.isStatic = value;
  }

  getAccessTypeText(value: number): string {
    return Object.entries(this.accessTypeMap).find(([_, v]) => v === value)?.[0] || 'public';
  }
} 