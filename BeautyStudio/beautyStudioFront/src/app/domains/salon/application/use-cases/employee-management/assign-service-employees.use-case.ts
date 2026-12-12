import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { EmployeeManagementRepository } from '../../ports/employee-management-repository.port';
import { AssignServiceEmployeesRequest } from '../../../domain/models/employee-management.model';

@Injectable({ providedIn: 'root' })
export class AssignServiceEmployeesUseCase {
  private readonly repo = inject(EmployeeManagementRepository);
  execute(request: AssignServiceEmployeesRequest): Observable<void> {
    return this.repo.assignServiceEmployees(request);
  }
}
