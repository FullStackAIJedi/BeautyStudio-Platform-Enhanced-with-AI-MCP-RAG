import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { EmployeeManagementRepository } from '../../ports/employee-management-repository.port';
import { EmployeeServices } from '../../../domain/models/employee-management.model';

@Injectable({ providedIn: 'root' })
export class GetEmployeeServicesUseCase {
  private readonly repo = inject(EmployeeManagementRepository);
  execute(employeeId: number): Observable<ApiResultOf<EmployeeServices>> {
    return this.repo.getEmployeeServices(employeeId);
  }
}
