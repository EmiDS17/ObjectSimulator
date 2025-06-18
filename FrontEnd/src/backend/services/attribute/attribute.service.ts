import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AttributeRepository } from '../../repositories/attribute-repository';
import { AttributeCreateModel } from './models/attribute-create-model';

@Injectable({
  providedIn: 'root'
})
export class AttributeService {
  constructor(private attributeRepository: AttributeRepository) {}

  createAttribute(attributeData: AttributeCreateModel, classId: number): Observable<any> {
    return this.attributeRepository.createAttribute(attributeData, classId);
  }

  updateAttribute(attributeData: any): Observable<any> {
    return this.attributeRepository.updateAttribute(attributeData);
  }

  deleteAttribute(id: number): Observable<any> {
    return this.attributeRepository.deleteAttribute(id);
  }
} 