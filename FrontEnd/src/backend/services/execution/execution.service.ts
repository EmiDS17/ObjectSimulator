import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ExecutionRepository } from '../../repositories/execution-repository';

export interface ParameterInstance {
  parameterName: string;
  instanceTypeName: string;
}

export interface MethodExecutionRequest {
  objectId: number;
  methodId: number;
  parameterInstances: ParameterInstance[];
  transformerName: string;
}

export interface Transformer {
  name: string;
}

export interface TransformersResponse {
  transformers: Transformer[];
}

@Injectable({
  providedIn: 'root'
})
export class ExecutionService {
  constructor(private executionRepository: ExecutionRepository) {}

  executeMethod(typeId: number, executionData: MethodExecutionRequest, apiKey: string): Observable<any> {
    return this.executionRepository.executeMethod(typeId, executionData, apiKey);
  }

  getTransformers(): Observable<Transformer[]> {
    return this.executionRepository.getTransformers();
  }
} 