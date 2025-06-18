import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { ButtonComponent } from '../../Oldcomponents/button/button.component';
import { InterfaceService } from '../../../backend/services/interface/interface.service';
import { InterfaceModel } from '../../../backend/services/interface/models/interface-list-model';
import { AlertComponent } from '../../Oldcomponents/alert/alert.component';
import { InterfaceDetailComponent } from '../../components/interface-detail/interface-detail.component';

@Component({
  selector: 'app-interface-list',
  standalone: true,
  imports: [CommonModule, RouterModule, ButtonComponent, AlertComponent, InterfaceDetailComponent],
  template: `
    <div class="container">
      <div class="header">
        <h2 class="large-text">Interface List</h2>
        <p class="medium-text">View and manage your interfaces</p>
      </div>

      <div class="content">
        <!-- Add Interface Button -->
        <div class="actions">
          <app-button 
            text="Add New Interface"
            className="primary"
            [onClick]="navigateToCreateInterface">
            <i>add</i>
          </app-button>
        </div>

        <!-- Loading State -->
        <div *ngIf="isLoading" class="loading">
          <i>hourglass_empty</i>
          <span>Loading interfaces...</span>
        </div>

        <!-- Empty State -->
        <div *ngIf="!isLoading && !error && (!interfaces || interfaces.length === 0)" class="empty-state">
          <i>folder_open</i>
          <span>No interfaces found. Create your first interface!</span>
        </div>

        <!-- Interface List -->
        <div *ngIf="!isLoading && interfaces && interfaces.length > 0" class="interface-list">
          <div *ngFor="let interfaceItem of interfaces" class="interface-card" (click)="showInterfaceDetails(interfaceItem)">
            <div class="interface-info">
              <h3>{{ interfaceItem.name }}</h3>
              <p class="namespace">Namespace: {{ interfaceItem.namespaceName }}</p>
              <div class="methods-summary">
                <span class="method-count">{{ interfaceItem.methods.length }} method(s)</span>
              </div>
            </div>
            <div class="interface-actions">
              <app-button 
                text="Delete"
                className="danger"
                [onClick]="deleteInterface.bind(this, interfaceItem.id)"
                [disabled]="isDeleting === interfaceItem.id"
                (click)="$event.stopPropagation()">
                <i>delete</i>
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

    <!-- Interface Detail Modal -->
    <app-interface-detail
      [show]="showModal"
      [interfaceData]="selectedInterface"
      (modalClose)="closeInterfaceDetails()">
    </app-interface-detail>
  `,
  styleUrls: ['./interface-list.component.css']
})
export class InterfaceListComponent implements OnInit {
  interfaces: InterfaceModel[] = [];
  isLoading: boolean = false;
  error: string | null = null;
  isDeleting: number | null = null;
  showModal: boolean = false;
  selectedInterface: InterfaceModel | null = null;

  constructor(
    private interfaceService: InterfaceService,
    private router: Router
  ) {}

  ngOnInit() {
    this.loadInterfaces();
  }

  loadInterfaces() {
    this.isLoading = true;
    this.error = null;

    this.interfaceService.listInterfaces().subscribe({
      next: (response) => {
        this.interfaces = response.interfaces;
        this.isLoading = false;
      },
      error: (error) => {
        this.error = error.error?.message || 'An error occurred while loading interfaces';
        this.isLoading = false;
        console.error('Error loading interfaces:', error);
      }
    });
  }

  deleteInterface(id: number) {
    if (confirm('Are you sure you want to delete this interface?')) {
      this.isDeleting = id;
      this.error = null;

      this.interfaceService.deleteInterface(id).subscribe({
        next: () => {
          this.interfaces = this.interfaces.filter(i => i.id !== id);
          this.isDeleting = null;
        },
        error: (error) => {
          this.error = error.error?.message || 'An error occurred while deleting the interface';
          this.isDeleting = null;
          console.error('Error deleting interface:', error);
        }
      });
    }
  }

  navigateToCreateInterface = () => {
    this.router.navigate(['/create-interface']);
  }

  showInterfaceDetails(interfaceItem: InterfaceModel) {
    this.selectedInterface = interfaceItem;
    this.showModal = true;
  }

  closeInterfaceDetails() {
    this.showModal = false;
    this.selectedInterface = null;
  }
} 