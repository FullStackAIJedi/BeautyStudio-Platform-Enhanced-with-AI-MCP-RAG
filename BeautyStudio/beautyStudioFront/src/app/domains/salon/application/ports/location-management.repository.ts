import { Observable } from 'rxjs';
import {
  LocationDto,
  LocationsPagedResultDto,
} from '../../infrastructure/api/dtos/location-management.dto';
import {
  CreateLocationRequest,
  LocationPaginationRequest,
  UpdateLocationRequest,
} from '../../domain/models/location-management.model';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';

export abstract class LocationManagementRepository {
  abstract getLocations(
    request: LocationPaginationRequest,
  ): Observable<ApiResultOf<LocationsPagedResultDto>>;

  abstract createLocation(request: CreateLocationRequest): Observable<ApiResultOf<LocationDto>>;

  abstract updateLocation(
    id: number,
    request: UpdateLocationRequest,
  ): Observable<ApiResultOf<LocationDto>>;

  abstract deleteLocation(id: number): Observable<ApiResultOf<void>>;
}
