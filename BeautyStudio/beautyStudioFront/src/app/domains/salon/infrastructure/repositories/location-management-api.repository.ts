import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { LocationDto, LocationsPagedResultDto } from '../api/dtos/location-management.dto';
import { LocationManagementApi } from '../api/location-management.api';
import { LocationManagementRepository } from '../../application/ports/location-management.repository';
import {
  CreateLocationRequest,
  LocationPaginationRequest,
  UpdateLocationRequest,
} from '../../domain/models/location-management.model';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';

@Injectable({
  providedIn: 'root',
})
export class LocationManagementApiRepository implements LocationManagementRepository {
  constructor(private readonly api: LocationManagementApi) {}

  getLocations(
    request: LocationPaginationRequest,
  ): Observable<ApiResultOf<LocationsPagedResultDto>> {
    return this.api.getLocations(request);
  }

  createLocation(request: CreateLocationRequest): Observable<ApiResultOf<LocationDto>> {
    return this.api.createLocation(request);
  }

  updateLocation(id: number, request: UpdateLocationRequest): Observable<ApiResultOf<LocationDto>> {
    return this.api.updateLocation(id, request);
  }

  deleteLocation(id: number): Observable<ApiResultOf<void>> {
    return this.api.deleteLocation(id);
  }
}
