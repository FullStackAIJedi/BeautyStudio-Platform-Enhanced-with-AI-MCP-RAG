import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { EmployeeManagementRepository } from '../../ports/employee-management-repository.port';
import { AssignEmployeeToServiceRequest } from '../../../domain/models/employee-management.model';

@Injectable({ providedIn: 'root' })
export class AssignEmployeeToServiceUseCase {
  private readonly repo = inject(EmployeeManagementRepository);
  execute(request: AssignEmployeeToServiceRequest): Observable<void> {
    return this.repo.assignEmployeeToService(request);
  }
}
