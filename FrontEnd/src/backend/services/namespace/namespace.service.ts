import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { NamespaceRepository } from '../../repositories/namespace-repository';
import { NamespaceCreateModel } from './models/namespace-create-model';

@Injectable({
  providedIn: 'root'
})
export class NamespaceService {
  constructor(private namespaceRepository: NamespaceRepository) {}

  createNamespace(namespaceData: NamespaceCreateModel): Observable<any> {
    return this.namespaceRepository.createNamespace(namespaceData);
  }
} 