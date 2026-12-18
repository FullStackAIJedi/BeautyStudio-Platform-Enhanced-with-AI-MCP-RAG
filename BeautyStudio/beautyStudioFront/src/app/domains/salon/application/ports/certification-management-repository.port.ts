import { Observable } from 'rxjs';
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
} from '../../infrastructure/api/dtos/certification-management.dto';

export abstract class CertificationManagementRepository {
  abstract getCertifications(
    request: CertificationPaginationRequest,
  ): Observable<ApiResultOf<EmployeeCertificationsPagedResultDto>>;

  abstract getEmployeeCertificationsById(
    employeeId: number,
    page: number,
    search?: string,
  ): Observable<ApiResultOf<EmployeeCertificationsOutputDto>>;

  abstract createCertification(
    request: CreateCertificationRequest,
  ): Observable<ApiResultOf<number>>;

  abstract editCertification(request: EditCertificationRequest): Observable<ApiResultOf<number>>;
  abstract deleteCertification(request: DeleteCertificationRequest): Observable<ApiResultOf<void>>;
}
