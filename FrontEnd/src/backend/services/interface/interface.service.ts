import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { InterfaceRepository } from '../../repositories/interface-repository';
import { InterfaceCreateModel } from './models/interface-create-model';

@Injectable({
  providedIn: 'root'
})
export class InterfaceService {
  constructor(private interfaceRepository: InterfaceRepository) {}

  createInterface(interfaceData: InterfaceCreateModel): Observable<any> {
    return this.interfaceRepository.createInterface(interfaceData);
  }
} 