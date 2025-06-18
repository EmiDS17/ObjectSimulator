import { HttpClient, HttpHeaders } from "@angular/common/http";
import environments from "../../app/environments";
import ApiRepository from "./api-repository";
import { Injectable } from "@angular/core";
import { Observable, catchError, map } from "rxjs";
import { MethodExecutionRequest, Transformer, TransformersResponse } from "../services/execution/execution.service";

@Injectable({
    providedIn: 'root'
})
export class ExecutionRepository extends ApiRepository {
    constructor(http: HttpClient) {
        super(environments.objectSimulatorApi, 'api/v1', http);
    }

    executeMethod(typeId: number, executionData: MethodExecutionRequest, apiKey: string): Observable<any> {
        // Override headers to include API key
        const headersWithApiKey = {
            headers: new HttpHeaders({
                accept: 'application/json',
                Authorization: localStorage.getItem('token') ?? '',
                'X-API-Key': apiKey
            }),
        };

        return this._http
            .post<any>(`${this.fullEndpoint}/Types/${typeId}/execute`, executionData, headersWithApiKey)
            .pipe(catchError(this.handleError));
    }

    getTransformers(): Observable<Transformer[]> {
        return this.get<TransformersResponse>('Transformers').pipe(
            map(response => response.transformers)
        );
    }
} 