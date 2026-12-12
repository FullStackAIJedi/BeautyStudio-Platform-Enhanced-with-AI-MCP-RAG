import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { EmployeeManagementRepository } from '../../ports/employee-management-repository.port';
import { DeleteEmployeeCertificationsRequest } from '../../../domain/models/employee-management.model';

@Injectable({ providedIn: 'root' })
export class DeleteEmployeeCertificationsUseCase {
  private readonly repo = inject(EmployeeManagementRepository);
  execute(request: DeleteEmployeeCertificationsRequest): Observable<void> {
    return this.repo.deleteEmployeeCertifications(request);
  }
}
