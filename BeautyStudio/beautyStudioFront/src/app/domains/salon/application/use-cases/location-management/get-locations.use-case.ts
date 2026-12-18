import { Injectable, inject } from '@angular/core';
import { LocationManagementRepository } from '../../ports/location-management.repository';
import { LocationPaginationRequest } from '../../../domain/models/location-management.model';

@Injectable({
  providedIn: 'root',
})
export class GetLocationsUseCase {
  private readonly repository = inject(LocationManagementRepository);

  execute(request: LocationPaginationRequest) {
    return this.repository.getLocations(request);
  }
}
