import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { ClassService } from '../../../backend/services/class/class.service';
import { ClassDetailModel } from '../../../backend/services/class/models/class-detail-model';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';
import { HttpErrorResponse } from '@angular/common/http';
import { MethodModifierComponent } from '../../components/method-modifier/method-modifier.component';
import { AttributeService } from '../../../backend/services/attribute/attribute.service';
import { AttributeEditorComponent } from '../../components/attribute-editor/attribute-editor.component';
import { getAccessTypeText } from '../../utils/access-type.util';

@Component({
  selector: 'app-class-detail',
  standalone: true,
  imports: [CommonModule, RouterModule, ButtonComponent, AlertComponent, MethodModifierComponent, AttributeEditorComponent],
  template: `
    <div class="container">
      <div class="header">
        <h2 class="large-text">Class Details</h2>
        <p class="medium-text">View detailed information about the class</p>
      </div>

      <div class="content">
        <!-- Loading State -->
        <div *ngIf="loading" class="loading">
          <i>hourglass_empty</i>
          <span>Loading class details...</span>
        </div>

        <!-- Class Details -->
        <div *ngIf="classDetails && !loading" class="class-details">
          <div class="class-header">
            <h3>{{ classDetails.name }} (ID: {{ classDetails.id }})</h3>
            <div class="class-modifiers">
              <span>Abstract : {{ classDetails.isAbstract }}</span>
              <span>Sealed : {{ classDetails.isSealed }}</span>
              <span>Extends: {{ classDetails.baseClass?.name }}</span>
              <span>Namespace: {{ classDetails.namespace?.name }}</span>
            </div>
          </div>

          <!-- Attributes Section -->
          <div class="section">
            <h4>Attributes</h4>
            <div class="table-container">
              <table>
                <thead>
                  <tr>
                    <th>Name</th>
                    <th>Reference Type</th>
                    <th>Instance Type</th>
                    <th>Access</th>
                    <th>Static</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  <tr *ngFor="let attribute of classDetails.attributes">
                    <td>{{ attribute.name }}</td>
                    <td>{{ attribute.referenceType.name }}</td>
                    <td>{{ attribute.instanceType.name }}</td>
                    <td>{{ getAccessTypeText(attribute.accessType) }}</td>
                    <td>{{ attribute.isStatic ? 'Yes' : 'No' }}</td>
                    <td>
                      <app-button 
                        text="Edit"
                        className="primary"
                        [onClick]="showEditAttribute.bind(this, attribute)">
                        <i>edit</i>
                      </app-button>
                      <app-button 
                        text="Delete"
                        className="danger"
                        [onClick]="deleteAttribute.bind(this, attribute.id)"
                        [disabled]="isDeletingAttribute === attribute.id">
                        <i>delete</i>
                      </app-button>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>

          <!-- Interfaces Section -->
          <div class="section">
            <h4>Interfaces</h4>
            <ul>
              <li *ngFor="let iface of classDetails.interfaces">
                {{ iface.name }}
                <app-button 
                  text="Delete"
                  className="danger"
                  [onClick]="deleteInterface.bind(this, iface.id)"
                  [disabled]="isDeletingInterface === iface.id">
                  <i>delete</i>
                </app-button>
              </li>
            </ul>
          </div>

          <!-- Methods Section -->
          <div class="section">
            <h4>Methods</h4>
            <div *ngFor="let method of classDetails.methods" class="method-card">
              <div class="method-header">
                <h5>{{ method.name }} (ID: {{ method.id }})</h5>
                <div class="method-modifiers">
                  <p>Abstract: {{ method.isAbstract}}</p>
                  <p>Sealed: {{ method.isSealed}}</p>
                  <p>Static: {{ method.isStatic}}</p>
                  <p>Virtual: {{ method.isVirtual}}</p>
                  <p>Override: {{ method.isOverride}}</p>
                  <p>Returns: {{ method.returnType.name }}</p>
                  <p>Access: {{ getAccessTypeText(method.accessType) }}</p>
                  <app-button 
                    text="Delete"
                    className="danger"
                    [onClick]="deleteMethod.bind(this, method.id)"
                    [disabled]="isDeletingMethod === method.id">
                    <i>delete</i>
                  </app-button>
                </div>
              </div>

              <!-- Parameters -->
              <div class="method-section">
                <div class="section-header">
                  <h6>Parameters</h6>
                  <button class="add-button" (click)="showAddParameter(method.id)">
                    <i>add</i>
                    <span>Add Parameter</span>
                  </button>
                </div>
                <ul>
                  <li *ngFor="let param of method.parameters">
                    {{ param.name }}: {{ param.simulatedType.name }}
                  </li>
                </ul>
              </div>

              <!-- Local Variables -->
              <div class="method-section">
                <div class="section-header">
                  <h6>Local Variables</h6>
                  <button class="add-button" (click)="showAddVariable(method.id)">
                    <i>add</i>
                    <span>Add Variable</span>
                  </button>
                </div>
                <ul>
                  <li *ngFor="let variable of method.localVariables">
                    {{ variable.name }}: {{ variable.referenceType.name }} ({{ variable.instanceType.name }})
                  </li>
                </ul>
              </div>

              <!-- Inner Methods -->
              <div class="method-section">
                <div class="section-header">
                  <h6>Inner Methods</h6>
                  <button class="add-button" (click)="showAddInnerMethod(method.id)">
                    <i>add</i>
                    <span>Add Inner Method</span>
                  </button>
                </div>
                <ul>
                  <li *ngFor="let innerMethod of method.innerMethods">
                    <div class="inner-method">
                      <span class="inner-method-name">{{innerMethod.source + " --> " + innerMethod.methodName }}</span>
                      <div class="parameter-instances" *ngIf="innerMethod.parameterInstances.length > 0">
                        <strong>Parameter Instances:</strong>
                        <ul>
                          <li *ngFor="let paramInstance of innerMethod.parameterInstances">
                            {{ paramInstance.name }}: {{ paramInstance.instanceType.name }}
                          </li>
                        </ul>
                      </div>
                    </div>
                  </li>
                </ul>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Method Modifier Component -->
    <app-method-modifier
      [show]="showModal"
      [type]="editingType"
      [isLoading]="isLoading"
      (cancel)="cancelEdit()"
      (confirm)="onModifierConfirm($event)">
    </app-method-modifier>

    <!-- Attribute Editor Component -->
    <app-attribute-editor
      [show]="showAttributeEditor"
      [isLoading]="isLoading"
      [attribute]="selectedAttribute"
      (cancel)="cancelAttributeEdit()"
      (confirm)="onAttributeEditConfirm($event)">
    </app-attribute-editor>

    <!-- Alert Component -->
    <app-alert
      [show]="!!error"
      type="error"
      title="Error"
      [message]="error || ''"
      (close)="error = null">
    </app-alert>
  `,
  styleUrls: ['./class-detail.component.css']
})
export class ClassDetailComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private classService = inject(ClassService);
  private attributeService = inject(AttributeService);
  
  classDetails: ClassDetailModel | null = null;
  loading = true;
  error: string | null = null;
  isDeletingAttribute: number | null = null;
  isDeletingMethod: number | null = null;
  isDeletingInterface: number | null = null;
  isLoading = false;
  editingMethodId: number | null = null;
  editingType: 'parameter' | 'variable' | 'innerMethod' | null = null;
  showModal = false;
  showAttributeEditor = false;
  selectedAttribute: any = null;

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (isNaN(id)) {
      this.error = 'Invalid class ID';
      this.loading = false;
      return;
    }
    
    this.loadClassDetails(id);
  }

  loadClassDetails(id: number): void {
    this.classService.getClassById(id).subscribe({
      next: (data: ClassDetailModel) => {
        this.classDetails = data;
        this.loading = false;
        console.log(this.classDetails);
      },
      error: (error: HttpErrorResponse) => {
        this.error = 'Error loading class details';
        this.loading = false;
        console.error('Error loading class details:', error);
      }
    });

  }

  showEditAttribute(attribute: any): void {
    console.log(attribute);
    this.selectedAttribute = attribute;
    this.showAttributeEditor = true;
  }

  cancelAttributeEdit(): void {
    this.showAttributeEditor = false;
    this.selectedAttribute = null;
  }

  onAttributeEditConfirm(data: any): void {
    console.log(data);
    this.attributeService.updateAttribute(data).subscribe({
      next: () => {
        this.loadClassDetails(Number(this.route.snapshot.paramMap.get('id')));
        this.showAttributeEditor = false;
      },
      error: (error: HttpErrorResponse) => {
        this.error = error.error?.message || 'Error updating attribute';
        console.error('Error updating attribute:', error);
      }
    });
  }

  deleteAttribute(id: number): void {
    if (confirm('Are you sure you want to delete this attribute?')) {
      this.isDeletingAttribute = id;
      this.error = null;

      this.attributeService.deleteAttribute(id).subscribe({
        next: () => {
          if (this.classDetails) {
            this.classDetails.attributes = this.classDetails.attributes.filter(a => a.id !== id);
          }
          this.isDeletingAttribute = null;
        },
        error: (error: HttpErrorResponse) => {
          if (error.error instanceof ErrorEvent) {
            this.error = 'An unexpected error occurred. Please try again later.';
          } else {
            const errorResponse = error.error;
            this.error = `${errorResponse.message}: ${errorResponse.details}`;
          }
          this.isDeletingAttribute = null;
          console.error('Error deleting attribute:', error.error);
        }
      });
    }
  }

  deleteMethod(id: number): void {
    if (confirm('Are you sure you want to delete this method?')) {
      this.isDeletingMethod = id;
      this.error = null;

      const classId = Number(this.route.snapshot.paramMap.get('id'));
      this.classService.deleteMethod(classId, id).subscribe({
        next: () => {
          if (this.classDetails) {
            this.classDetails.methods = this.classDetails.methods.filter(m => m.id !== id);
          }
          this.isDeletingMethod = null;
        },
        error: (error: HttpErrorResponse) => {
          if (error.error instanceof ErrorEvent) {
            this.error = 'An unexpected error occurred. Please try again later.';
          } else {
            const errorResponse = error.error;
            this.error = `${errorResponse.message}: ${errorResponse.details}`;
          }
          this.isDeletingMethod = null;
          console.error('Error deleting method:', error.error);
        }
      });
    }
  }

  deleteInterface(interfaceId: number): void {
    if (!this.classDetails) return;
    const classId = this.classDetails.id;
    if (confirm('Are you sure you want to delete this interface?')) {
      this.isDeletingInterface = interfaceId;
      this.classService.removeInterface(classId, interfaceId).subscribe({
        next: () => {
          if (this.classDetails) {
            this.classDetails.interfaces = this.classDetails.interfaces.filter(i => i.id !== interfaceId);
          }
          this.isDeletingInterface = null;
        },
        error: (error) => {
          this.error = error.error?.message || 'Error deleting interface';
          this.isDeletingInterface = null;
          console.error('Error deleting interface:', error);
        }
      });
    }
  }

  showAddParameter(methodId: number) {
    this.editingMethodId = methodId;
    this.editingType = 'parameter';
    this.showModal = true;
  }

  showAddVariable(methodId: number) {
    this.editingMethodId = methodId;
    this.editingType = 'variable';
    this.showModal = true;
  }

  showAddInnerMethod(methodId: number) {
    this.editingMethodId = methodId;
    this.editingType = 'innerMethod';
    this.showModal = true;
  }

  cancelEdit() {
    this.editingMethodId = null;
    this.editingType = null;
    this.showModal = false;
  }

  onModifierConfirm(data: any) {
    if (!this.editingMethodId) return;

    const classId = Number(this.route.snapshot.paramMap.get('id'));
    this.isLoading = true;

    switch (this.editingType) {
      case 'parameter':
        this.classService.addParameterToMethod(classId, this.editingMethodId, data).subscribe({
          next: () => {
            this.loadClassDetails(classId);
            this.cancelEdit();
          },
          error: (error: HttpErrorResponse) => {
            this.error = error.error?.message || 'Error adding parameter';
            console.error('Error adding parameter:', error);
          },
          complete: () => {
            this.isLoading = false;
          }
        });
        break;

      case 'variable':
        this.classService.addLocalVariableToMethod(classId, this.editingMethodId, data).subscribe({
          next: () => {
            this.loadClassDetails(classId);
            this.cancelEdit();
          },
          error: (error: HttpErrorResponse) => {
            this.error = error.error?.message || 'Error adding local variable';
            console.error('Error adding local variable:', error);
          },
          complete: () => {
            this.isLoading = false;
          }
        });
        break;

      case 'innerMethod':
        this.classService.addInnerMethodToMethod(classId, this.editingMethodId, data).subscribe({
          next: () => {
            this.loadClassDetails(classId);
            this.cancelEdit();
          },
          error: (error: HttpErrorResponse) => {
            this.error = error.error?.message || 'Error adding inner method';
            console.error('Error adding inner method:', error);
          },
          complete: () => {
            this.isLoading = false;
          }
        });
        break;
    }
  }

  getAccessTypeText(value: number): string {
    return getAccessTypeText(value);
  }
} 