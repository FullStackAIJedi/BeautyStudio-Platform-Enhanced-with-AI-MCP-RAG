import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { EmployeeManagementRepository } from '../../ports/employee-management-repository.port';
import { UpdateEmployeeProfileRequest } from '../../../domain/models/employee-management.model';

@Injectable({ providedIn: 'root' })
export class UpdateEmployeeProfileUseCase {
  private readonly repo = inject(EmployeeManagementRepository);
  execute(request: UpdateEmployeeProfileRequest): Observable<void> {
    return this.repo.updateEmployeeProfile(request);
  }
}
