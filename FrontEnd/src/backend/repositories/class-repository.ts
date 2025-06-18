import { HttpClient } from "@angular/common/http";
import environments from "../../app/environments";
import ApiRepository from "./api-repository";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { ClassBasicInfoModel } from "../services/class/models/class-basic-info-model";
import { ClassCreateModel } from "../services/class/models/class-create-model";
import { MethodCreateModel } from "../services/class/models/method-create-model";
import { ClassDetailModel } from '../services/class/models/class-detail-model';
import { ImplementInterfaceModel } from '../services/class/models/implement-interface-model';

interface ClassesResponse {
    classes: ClassBasicInfoModel[];
}

interface MethodExecutionData {
  objectId: number;
  methodId: number;
}

@Injectable({
    providedIn: 'root'
})
export class ClassRepository extends ApiRepository {
    constructor(http: HttpClient) {
        super(environments.objectSimulatorApi, 'api/v1', http);
    }

    getClasses(): Observable<ClassesResponse> {
        return this.get('Classes');
    }

    getClassById(id: number): Observable<ClassDetailModel> {
        return this.get<ClassDetailModel>(`Classes/${id}`);
    }

    createClass(classData: ClassCreateModel): Observable<any> {
        console.log(classData);
        console.log(classData.name);
        return this.post(classData, 'Classes');
    }

    deleteClass(id: number): Observable<any> {
        return this.delete(`Classes/${id}`);
    }

    createMethod(classId: number, methodData: MethodCreateModel): Observable<any> {
        return this.post(methodData, `Classes/${classId}/methods`);
    }



    deleteMethod(classId: number, methodId: number): Observable<any> {
        return this.delete(`Classes/${classId}/methods/${methodId}`);
    }

    executeMethod(classId: number, executionData: MethodExecutionData) {
        console.log(executionData);
        console.log(classId);
        return this.post(executionData,`Classes/${classId}/execute`);
    }

    addParameterToMethod(classId: number, methodId: number, parameterData: { parameterName: string, simulatedTypeName: string }): Observable<any> {
        return this.post(parameterData, `Classes/${classId}/methods/${methodId}/parameters`);
    }

    addLocalVariableToMethod(classId: number, methodId: number, variableData: { localVariableName: string, referenceTypeName: string, instanceTypeName: string }): Observable<any> {
        return this.post(variableData, `Classes/${classId}/methods/${methodId}/local-variables`);
    }

    addInnerMethodToMethod(classId: number, methodId: number, innerMethodData: { innerMethodId: number, callerName: string }): Observable<any> {
        return this.post(innerMethodData, `Classes/${classId}/methods/${methodId}/inner-methods`);
    }

    implementInterface(classId: number, interfaceData: ImplementInterfaceModel): Observable<any> {
        return this.post(interfaceData, `Classes/${classId}/interfaces`);
    }

    deleteInterfaceFromClass(classId: number, interfaceId: number): Observable<any> {
        return this.delete(`Classes/${classId}/interfaces/${interfaceId}`);
    }
}