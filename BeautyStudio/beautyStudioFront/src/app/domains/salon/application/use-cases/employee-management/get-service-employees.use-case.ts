import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { EmployeeManagementRepository } from '../../ports/employee-management-repository.port';
import { ServiceEmployees } from '../../../domain/models/employee-management.model';

@Injectable({ providedIn: 'root' })
export class GetServiceEmployeesUseCase {
  private readonly repo = inject(EmployeeManagementRepository);
  execute(serviceId: number): Observable<ApiResultOf<ServiceEmployees>> {
    return this.repo.getServiceEmployees(serviceId);
  }
}
