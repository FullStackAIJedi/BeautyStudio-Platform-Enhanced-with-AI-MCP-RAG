import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { EmployeeOutputDto } from '../../../infrastructure/api/dtos/employee-output.dto';
import { ServiceManagementRepository } from '../../ports/service-management-repository.port';

@Injectable({ providedIn: 'root' })
export class GetServiceEmployeesUseCase {
  private readonly repo = inject(ServiceManagementRepository);

  execute(serviceId: number): Observable<ApiResultOf<EmployeeOutputDto[]>> {
    return this.repo.getServiceEmployees(serviceId);
  }
}
