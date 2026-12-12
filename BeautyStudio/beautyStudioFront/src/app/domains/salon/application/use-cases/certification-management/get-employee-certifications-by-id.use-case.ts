import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { EmployeeCertificationsOutputDto } from '../../../infrastructure/api/dtos/certification-management.dto';
import { CertificationManagementRepository } from '../../ports/certification-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';

@Injectable({ providedIn: 'root' })
export class GetEmployeeCertificationsByIdUseCase {
  private repository = inject(CertificationManagementRepository);

  execute(
    employeeId: number,
    page: number,
    search?: string,
  ): Observable<ApiResultOf<EmployeeCertificationsOutputDto>> {
    return this.repository.getEmployeeCertificationsById(employeeId, page, search);
  }
}
