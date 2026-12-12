import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CertificationManagementRepository } from '../../application/ports/certification-management-repository.port';

import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import {
  CertificationPaginationRequest,
  CreateCertificationRequest,
  EditCertificationRequest,
  DeleteCertificationRequest,
} from '../../domain/models/certification.model';
import {
  EmployeeCertificationsOutputDto,
  EmployeeCertificationsPagedResultDto,
} from '../api/dtos/certification-management.dto';
import { CertificationМanagementApi } from '../api/certification-management.api';

@Injectable({ providedIn: 'root' })
export class CertificationManagementApiRepository extends CertificationManagementRepository {
  private api = inject(CertificationМanagementApi);

  getCertifications(
    request: CertificationPaginationRequest,
  ): Observable<ApiResultOf<EmployeeCertificationsPagedResultDto>> {
    return this.api.getCertifications(request);
  }

  getEmployeeCertificationsById(
    employeeId: number,
    page: number,
    search?: string,
  ): Observable<ApiResultOf<EmployeeCertificationsOutputDto>> {
    return this.api.getEmployeeCertificationsById(employeeId, page, search);
  }

  createCertification(request: CreateCertificationRequest): Observable<ApiResultOf<number>> {
    return this.api.createCertification(request);
  }

  editCertification(request: EditCertificationRequest): Observable<ApiResultOf<number>> {
    return this.api.editCertification(request);
  }

  deleteCertification(request: DeleteCertificationRequest): Observable<ApiResultOf<void>> {
    return this.api.deleteCertification(request);
  }
}
