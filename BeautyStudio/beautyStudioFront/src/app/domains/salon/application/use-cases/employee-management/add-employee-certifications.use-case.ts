import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { EmployeeManagementRepository } from '../../ports/employee-management-repository.port';
import { AddEmployeeCertificationsRequest } from '../../../domain/models/employee-management.model';

@Injectable({ providedIn: 'root' })
export class AddEmployeeCertificationsUseCase {
  private readonly repo = inject(EmployeeManagementRepository);
  execute(request: AddEmployeeCertificationsRequest): Observable<void> {
    return this.repo.addEmployeeCertifications(request);
  }
}
