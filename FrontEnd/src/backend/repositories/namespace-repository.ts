import { HttpClient } from "@angular/common/http";
import environments from "../../app/environments";
import ApiRepository from "./api-repository";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { NamespaceCreateModel } from "../services/namespace/models/namespace-create-model";

@Injectable({
    providedIn: 'root'
})
export class NamespaceRepository extends ApiRepository {
    constructor(http: HttpClient) {
        super(environments.objectSimulatorApi, 'api/v1', http);
    }

    createNamespace(namespaceData: NamespaceCreateModel): Observable<any> {
        console.log(namespaceData);
        return this.post(namespaceData, 'Namespaces');
    }
} 