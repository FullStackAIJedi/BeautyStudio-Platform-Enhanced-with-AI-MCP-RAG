import { Injectable } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { LocationDto, LocationsPagedResultDto } from './dtos/location-management.dto';
import { API_CONFIG } from 'src/app/core/http/api.config';
import { BaseHttpService } from 'src/app/core/http/base-http.service';
import {
  CreateLocationRequest,
  LocationPaginationRequest,
  UpdateLocationRequest,
} from '../../domain/models/location-management.model';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';

@Injectable({
  providedIn: 'root',
})
export class LocationManagementApi {
  private readonly baseUrl = `${API_CONFIG.salon}/locations`;

  constructor(private readonly http: BaseHttpService) {}

  getLocations(
    request: LocationPaginationRequest,
  ): Observable<ApiResultOf<LocationsPagedResultDto>> {
    const params = new HttpParams()
      .set('page', request.page.toString())
      .set('search', request.search ?? '');

    return this.http.get<LocationsPagedResultDto>(`${this.baseUrl}`, params);
  }

  createLocation(request: CreateLocationRequest): Observable<ApiResultOf<LocationDto>> {
    return this.http.post<LocationDto>(`${this.baseUrl}`, request);
  }

  updateLocation(id: number, request: UpdateLocationRequest): Observable<ApiResultOf<LocationDto>> {
    return this.http.put<LocationDto>(`${this.baseUrl}/${id}`, request);
  }

  deleteLocation(id: number): Observable<ApiResultOf<void>> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
