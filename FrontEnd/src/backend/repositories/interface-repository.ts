import { HttpClient } from "@angular/common/http";
import environments from "../../app/environments";
import ApiRepository from "./api-repository";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { InterfaceCreateModel } from "../services/interface/models/interface-create-model";
import { InterfaceListModel } from "../services/interface/models/interface-list-model";

@Injectable({
    providedIn: 'root'
})
export class InterfaceRepository extends ApiRepository {
    constructor(http: HttpClient) {
        super(environments.objectSimulatorApi, 'api/v1', http);
    }

    createInterface(interfaceData: InterfaceCreateModel): Observable<any> {
        console.log(interfaceData);
        return this.post(interfaceData, 'Interfaces');
    }

    listInterfaces(): Observable<InterfaceListModel> {
        return this.get('Interfaces');
    }

    deleteInterface(id: number): Observable<any> {
        return this.delete(`Interfaces/${id}`);
    }
} 