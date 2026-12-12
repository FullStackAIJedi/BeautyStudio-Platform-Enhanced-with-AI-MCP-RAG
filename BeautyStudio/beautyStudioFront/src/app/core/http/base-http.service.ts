import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { ApiResultOf } from './contracts/api-result.model';

@Injectable({
  providedIn: 'root',
})
export class BaseHttpService {
  private readonly http = inject(HttpClient);

  private readonly options = {
    withCredentials: true,
  };

  get<T>(url: string, params?: HttpParams): Observable<ApiResultOf<T>> {
    return this.http.get<ApiResultOf<T>>(url, {
      ...this.options,
      params,
    });
  }

  post<T, TRequest = unknown>(url: string, body: TRequest): Observable<ApiResultOf<T>> {
    return this.http.post<ApiResultOf<T>>(url, body, this.options);
  }

  put<T, TRequest = unknown>(url: string, body: TRequest): Observable<ApiResultOf<T>> {
    return this.http.put<ApiResultOf<T>>(url, body, this.options);
  }

  patch<T, TRequest = unknown>(url: string, body: TRequest): Observable<ApiResultOf<T>> {
    return this.http.patch<ApiResultOf<T>>(url, body, this.options);
  }

  delete<T = void>(url: string): Observable<ApiResultOf<T>> {
    return this.http.delete<ApiResultOf<T>>(url, this.options);
  }

  deleteWithBody<T = void, TRequest = unknown>(
    url: string,
    body: TRequest,
  ): Observable<ApiResultOf<T>> {
    return this.http.request<ApiResultOf<T>>('delete', url, {
      ...this.options,
      body,
    });
  }
}
