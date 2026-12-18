import { Injectable, inject } from '@angular/core';
import { LocationManagementRepository } from '../../ports/location-management.repository';
import { UpdateLocationRequest } from '../../../domain/models/location-management.model';

@Injectable({
  providedIn: 'root',
})
export class UpdateLocationUseCase {
  private readonly repository = inject(LocationManagementRepository);

  execute(id: number, request: UpdateLocationRequest) {
    return this.repository.updateLocation(id, request);
  }
}
