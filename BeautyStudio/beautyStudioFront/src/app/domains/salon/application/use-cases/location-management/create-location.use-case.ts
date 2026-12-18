import { Injectable, inject } from '@angular/core';
import { LocationManagementRepository } from '../../ports/location-management.repository';
import { CreateLocationRequest } from '../../../domain/models/location-management.model';

@Injectable({
  providedIn: 'root',
})
export class CreateLocationUseCase {
  private readonly repository = inject(LocationManagementRepository);

  execute(request: CreateLocationRequest) {
    return this.repository.createLocation(request);
  }
}
