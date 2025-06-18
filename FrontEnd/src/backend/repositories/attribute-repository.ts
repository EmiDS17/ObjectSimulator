import { HttpClient } from "@angular/common/http";
import environments from "../../app/environments";
import ApiRepository from "./api-repository";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { AttributeCreateModel } from "../services/attribute/models/attribute-create-model";

@Injectable({
    providedIn: 'root'
})
export class AttributeRepository extends ApiRepository {
    constructor(http: HttpClient) {
        super(environments.objectSimulatorApi, 'api/v1', http);
    }

    createAttribute(attributeData: AttributeCreateModel, classId: number): Observable<any> {
        console.log(attributeData);
        return this.post(attributeData, 'Attributes?classId=' + classId);
    }

    updateAttribute(attributeData: any): Observable<any> {
        console.log(attributeData);
        return this.putById(attributeData.id, attributeData, 'Attributes');
    }

    deleteAttribute(id: number): Observable<any> {
        return this.delete(`Attributes/${id}`);
    }
} 