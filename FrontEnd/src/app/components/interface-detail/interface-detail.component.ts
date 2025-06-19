import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InterfaceModel } from '../../../backend/services/interface/models/interface-list-model';
import { ModalComponent } from '../shared/modal/modal.component';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';

@Component({
  selector: 'app-interface-detail',
  standalone: true,
  imports: [CommonModule, ModalComponent, ButtonComponent],
  template: `
    <app-modal
      [isOpen]="show"
      [title]="''"
      size="large"
      [showFooter]="false"
      [showCloseButton]="false"
      (modalClose)="close()">
      
      <div class="interface-content" *ngIf="interfaceData">
        <!-- Header -->
        <div class="interface-header">
          <h1 class="interface-title">{{ interfaceData.name }} (ID: {{ interfaceData.id }})</h1>
          <p class="interface-subtitle">Interface Details</p>
        </div>

        <!-- Info Cards Grid -->
        <div class="info-grid">
          <div class="info-card">
            <div class="info-card-value">{{ interfaceData.namespaceName }}</div>
            <div class="info-card-label">Namespace</div>
          </div>
          
          <div class="info-card">
            <div class="info-card-value">{{ interfaceData.methods.length }}</div>
            <div class="info-card-label">Methods</div>
          </div>
          
          <div class="info-card">
            <div class="info-card-value">{{ getTotalParameters() }}</div>
            <div class="info-card-label">Total Parameters</div>
          </div>
        </div>

        <!-- Methods Section -->
        <div class="methods-section">
          <h2 class="section-title">Methods</h2>

          <!-- No methods state -->
          <div *ngIf="interfaceData.methods.length === 0" class="no-methods">
            No methods defined for this interface
          </div>

          <!-- Methods Grid -->
          <div *ngIf="interfaceData.methods.length > 0" class="methods-grid">
            <div *ngFor="let method of interfaceData.methods" class="method-card">
              <!-- Method Header -->
              <div class="method-header">
                <h3 class="method-name">{{ method.methodName }} <span *ngIf="$any(method).id">(ID: {{ $any(method).id }})</span></h3>
                <div class="return-type-badge">{{ method.returnTypeName }}</div>
              </div>

              <!-- Parameters Section -->
              <div class="parameters-section">
                <h4 class="parameters-title">Parameters</h4>

                <!-- No parameters -->
                <div *ngIf="method.parameters.length === 0" class="no-parameters">
                  No parameters required
                </div>

                <!-- Parameters List -->
                <div *ngIf="method.parameters.length > 0" class="parameters-list">
                  <div *ngFor="let param of method.parameters" class="parameter-item">
                    <span class="parameter-name">{{ param.parameterName }}</span>
                    <span class="parameter-type">{{ param.referenceTypeName }}</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Footer -->
        <div class="modal-footer">
          <app-button 
            text="Close"
            className="primary"
            [onClick]="close">
          </app-button>
        </div>
      </div>
    </app-modal>
  `,
  styleUrls: ['./interface-detail.component.css']
})
export class InterfaceDetailComponent {
  @Input() show: boolean = false;
  @Input() interfaceData: InterfaceModel | null = null;
  @Output() modalClose = new EventEmitter<void>();

  close = () => {
    this.modalClose.emit();
  }

  getTotalParameters(): number {
    if (!this.interfaceData) return 0;
    return this.interfaceData.methods.reduce((total, method) => total + method.parameters.length, 0);
  }
} 