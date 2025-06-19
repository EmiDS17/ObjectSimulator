import { Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';
import { ClassRepository } from '../../repositories/class-repository';
import { ClassBasicInfoModel } from './models/class-basic-info-model';
import { ClassCreateModel } from './models/class-create-model';
import { MethodCreateModel } from './models/method-create-model';
import { ClassDetailModel } from './models/class-detail-model';
import { ImplementInterfaceModel } from './models/implement-interface-model';

interface MethodExecutionData {
  objectId: number;
  methodId: number;
}

@Injectable({
  providedIn: 'root'
})
export class ClassService {
  constructor(private classRepository: ClassRepository) {}

  getClasses(): Observable<ClassBasicInfoModel[]> {
    return this.classRepository.getClasses().pipe(
      map(response => response.classes)
    );
  }

  getClassById(id: number): Observable<ClassDetailModel> {
    return this.classRepository.getClassById(id);
  }

  createClass(classData: ClassCreateModel): Observable<any> {
    return this.classRepository.createClass(classData);
  }

  deleteClass(id: number): Observable<any> {
    return this.classRepository.deleteClass(id);
  }

  createMethod(classId: number, methodData: MethodCreateModel): Observable<any> {
    console.log(classId);
    console.log(methodData);
    return this.classRepository.createMethod(classId, methodData);
  }



  deleteMethod(classId: number, methodId: number): Observable<any> {
    return this.classRepository.deleteMethod(classId, methodId);
  }

  executeMethod(classId: number, executionData: MethodExecutionData) {
    return this.classRepository.executeMethod(classId, executionData);
  }

  addParameterToMethod(classId: number, methodId: number, parameterData: { parameterName: string, simulatedTypeName: string }): Observable<any> {
    return this.classRepository.addParameterToMethod(classId, methodId, parameterData);
  }

  addLocalVariableToMethod(classId: number, methodId: number, variableData: { localVariableName: string, referenceTypeName: string, instanceTypeName: string }): Observable<any> {
    return this.classRepository.addLocalVariableToMethod(classId, methodId, variableData);
  }

  addInnerMethodToMethod(classId: number, methodId: number, innerMethodData: { innerMethodId: number, callerName: string }): Observable<any> {
    return this.classRepository.addInnerMethodToMethod(classId, methodId, innerMethodData);
  }

  implementInterface(classId: number, interfaceData: ImplementInterfaceModel): Observable<any> {
    return this.classRepository.implementInterface(classId, interfaceData);
  }

  removeInterface(classId: number, interfaceId: number): Observable<any> {
    return this.classRepository.deleteInterfaceFromClass(classId, interfaceId);
  }
} 