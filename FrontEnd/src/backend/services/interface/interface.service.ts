import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { InterfaceRepository } from '../../repositories/interface-repository';
import { InterfaceCreateModel } from './models/interface-create-model';
import { InterfaceListModel } from './models/interface-list-model';

@Injectable({
  providedIn: 'root'
})
export class InterfaceService {
  constructor(private interfaceRepository: InterfaceRepository) {}

  createInterface(interfaceData: InterfaceCreateModel): Observable<any> {
    return this.interfaceRepository.createInterface(interfaceData);
  }

  listInterfaces(): Observable<InterfaceListModel> {
    return this.interfaceRepository.listInterfaces();
  }

  deleteInterface(id: number): Observable<any> {
    return this.interfaceRepository.deleteInterface(id);
  }
} 