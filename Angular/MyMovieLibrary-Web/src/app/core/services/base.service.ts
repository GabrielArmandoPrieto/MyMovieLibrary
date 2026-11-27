// core/services/base.service.ts

import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { BaseModel } from '../../domain/models/base-model';


export abstract class BaseService<T extends BaseModel<T>> {
  protected http = inject(HttpClient);

  protected abstract readonly endpoint: string;

  protected abstract modelConstructor: new (data?: any) => T;

  protected get fullUrl(): string {
    const baseUrl = environment.apiUrl.endsWith('/')
      ? environment.apiUrl.slice(0, -1)
      : environment.apiUrl;
    const path = this.endpoint.startsWith('/') ? this.endpoint : `/${this.endpoint}`;
    return `${baseUrl}${path}`;
  }

  protected mapToModel(data: any): T {
    return new this.modelConstructor(data);
  }

  protected mapToModelList(data: any[]): T[] {
    if (!data || !Array.isArray(data)) return [];
    return data.map(item => this.mapToModel(item));
  }

  protected get<R = T[]>(
    path: string = '',
    params?: HttpParams | { [param: string]: any },
    mapAsList: boolean = true
  ): Observable<R> {
    const url = path ? `${this.fullUrl}/${path}` : this.fullUrl;
    return this.http.get<any>(url, { params }).pipe(
      map(response => {
        if (!response) return response;
        if (mapAsList && Array.isArray(response)) {
          return this.mapToModelList(response) as unknown as R;
        }
        return this.mapToModel(response) as unknown as R;
      }),
      catchError(this.handleError)
    );
  }

  protected post<R = T>(path: string = '', body: any = {}): Observable<R> {
    const url = path ? `${this.fullUrl}/${path}` : this.fullUrl;
    return this.http.post<any>(url, body).pipe(
      map(response => {
        if (response && typeof response === 'object' && !(response instanceof Array)) {
          // Si la respuesta es un payload que requiere mapeo a la clase
          return this.mapToModel(response) as unknown as R;
        }
        return response as R;
      }),
      catchError(this.handleError)
    );
  }

  protected put<R = T>(path: string = '', body: any = {}): Observable<R> {
    const url = path ? `${this.fullUrl}/${path}` : this.fullUrl;
    return this.http.put<any>(url, body).pipe(
      map(response => response ? (this.mapToModel(response) as unknown as R) : response),
      catchError(this.handleError)
    );
  }

  protected delete<R = any>(path: string = '', params?: any): Observable<R> {
    const url = path ? `${this.fullUrl}/${path}` : this.fullUrl;
    return this.http.delete<R>(url, { params }).pipe(
      catchError(this.handleError)
    );
  }

  protected handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = 'Ocurrió un error inesperado en la comunicación con el servidor.';

    if (error.error instanceof ErrorEvent) {
      // Error del lado del cliente / red
      errorMessage = `Error del cliente: ${error.error.message}`;
    } else if (error.status) {
      // Error retornado por el Backend
      errorMessage = `Error del backend [${error.status}]: ${error.error?.message || error.statusText}`;
    }

    console.error('BaseService Error:', error);
    return throwError(() => new Error(errorMessage));
  }
}
