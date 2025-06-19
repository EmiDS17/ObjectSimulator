import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { ClassService } from '../../../backend/services/class/class.service';
import { ClassBasicInfoModel } from '../../../backend/services/class/models/class-basic-info-model';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';

@Component({
  selector: 'app-class-list',
  standalone: true,
  imports: [CommonModule, RouterModule, ButtonComponent, AlertComponent],
  template: `
    <div class="container">
      <div class="header">
        <h2 class="large-text">Class List</h2>
        <p class="medium-text">View and manage your classes</p>
      </div>

      <div class="content">
        <!-- Add Class Button -->
        <div class="actions">
          <app-button 
            text="Add New Class"
            className="primary"
            [onClick]="navigateToCreateClass">
            <i>add</i>
          </app-button>
        </div>

        <!-- Loading State -->
        <div *ngIf="isLoading" class="loading">
          <i>hourglass_empty</i>
          <span>Loading classes...</span>
        </div>

        <!-- Empty State -->
        <div *ngIf="!isLoading && !error && (!classes || classes.length === 0)" class="empty-state">
          <i>folder_open</i>
          <span>No classes found. Create your first class!</span>
        </div>

        <!-- Class List -->
        <div *ngIf="!isLoading && classes && classes.length > 0" class="class-list">
          <div *ngFor="let classItem of classes" class="class-card">
            <div class="class-info" (click)="classItem.classId === 4 ? showBaseClassMessage() : navigateToClassDetails(classItem.classId)">
              <h3>{{ classItem.className }}</h3>
              <app-button 
                text="Delete"
                className="danger"
                [onClick]="classItem.classId === 4 ? showBaseClassMessage : deleteClass.bind(this, classItem.classId)"
                [disabled]="classItem.classId === 4 || isDeleting === classItem.classId"
                (click)="$event.stopPropagation()">
                <i>delete</i>
              </app-button>
            </div>
            <div class="class-actions">
              <app-button 
                text="Add Attribute"
                className="secondary"
                [onClick]="classItem.classId === 4 ? showBaseClassMessage : navigateToAddAttribute.bind(this, classItem.classId)"
                [disabled]="classItem.classId === 4"
                (click)="$event.stopPropagation()">
                <i>add_circle</i>
              </app-button>
              <app-button 
                text="Add Method"
                className="secondary"
                [onClick]="classItem.classId === 4 ? showBaseClassMessage : navigateToAddMethod.bind(this, classItem.classId)"
                [disabled]="classItem.classId === 4"
                (click)="$event.stopPropagation()">
                <i>add_circle</i>
              </app-button>
              <app-button 
                text="Implement Interface"
                className="tertiary"
                [onClick]="classItem.classId === 4 ? showBaseClassMessage : navigateToImplementInterface.bind(this, classItem.classId)"
                [disabled]="classItem.classId === 4"
                (click)="$event.stopPropagation()">
                <i>integration_instructions</i>
              </app-button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Alert Component -->
    <app-alert
      [show]="!!error"
      type="error"
      title="Error"
      [message]="error || ''"
      (close)="error = null">
    </app-alert>
  `,
  styleUrls: ['./class-list.component.css']
})
export class ClassListComponent implements OnInit {
  classes: ClassBasicInfoModel[] = [];
  isLoading: boolean = false;
  error: string | null = null;
  isDeleting: number | null = null;

  constructor(
    private classService: ClassService,
    private router: Router
  ) {}

  ngOnInit() {
    this.loadClasses();
  }

  loadClasses() {
    this.isLoading = true;
    this.error = null;

    this.classService.getClasses().subscribe({
      next: (response) => {
        this.classes = response;
        this.isLoading = false;
      },
      error: (error) => {
        this.error = error.error.message;
        this.isLoading = false;
        console.error('Error loading classes:', error);
      }
    });
  }

  deleteClass(id: number) {
    if (confirm('Are you sure you want to delete this class?')) {
      this.isDeleting = id;
      this.error = null;

      this.classService.deleteClass(id).subscribe({
        next: () => {
          this.classes = this.classes.filter(c => c.classId !== id);
          this.isDeleting = null;
        },
        error: (error) => {
          this.error = error.error.message;
          this.isDeleting = null;
          console.error('Error deleting class:', error);
        }
      });
    }
  }

  navigateToCreateClass = () => {
    this.router.navigate(['/create-class']);
  }

  navigateToAddAttribute(classId: number) {
    this.router.navigate(['/add-attribute', classId]);
  }

  navigateToAddMethod(classId: number) {
    this.router.navigate(['/add-method', classId]);
  }

  navigateToImplementInterface(classId: number) {
    this.router.navigate(['/implement-interface', classId]);
  }

  navigateToClassDetails(classId: number) {
    this.router.navigate(['/classes', classId]);
  }

  showBaseClassMessage = () => {
    this.error = 'Base class impossible to modify/delete';
  }
} 