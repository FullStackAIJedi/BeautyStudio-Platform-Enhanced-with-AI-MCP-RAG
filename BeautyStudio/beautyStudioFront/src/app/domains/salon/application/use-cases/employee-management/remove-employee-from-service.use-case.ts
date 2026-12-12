import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { EmployeeManagementRepository } from '../../ports/employee-management-repository.port';

@Injectable({ providedIn: 'root' })
export class RemoveEmployeeFromServiceUseCase {
  private readonly repo = inject(EmployeeManagementRepository);
  execute(serviceId: number, employeeId: number): Observable<void> {
    return this.repo.removeEmployeeFromService(serviceId, employeeId);
  }
}
