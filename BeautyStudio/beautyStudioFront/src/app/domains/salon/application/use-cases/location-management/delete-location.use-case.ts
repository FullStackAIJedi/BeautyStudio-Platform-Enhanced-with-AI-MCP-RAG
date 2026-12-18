import { Injectable, inject } from '@angular/core';
import { LocationManagementRepository } from '../../ports/location-management.repository';

@Injectable({
  providedIn: 'root',
})
export class DeleteLocationUseCase {
  private readonly repository = inject(LocationManagementRepository);

  execute(id: number) {
    return this.repository.deleteLocation(id);
  }
}
