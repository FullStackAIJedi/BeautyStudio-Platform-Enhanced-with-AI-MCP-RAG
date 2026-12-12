import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CertificationManagementRepository } from '../../ports/certification-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { CertificationPaginationRequest } from '../../../domain/models/certification.model';
import { EmployeeCertificationsPagedResultDto } from '../../../infrastructure/api/dtos/certification-management.dto';

@Injectable({ providedIn: 'root' })
export class GetCertificationsUseCase {
  private repo = inject(CertificationManagementRepository);

  execute(
    request: CertificationPaginationRequest,
  ): Observable<ApiResultOf<EmployeeCertificationsPagedResultDto>> {
    return this.repo.getCertifications(request);
  }
}
