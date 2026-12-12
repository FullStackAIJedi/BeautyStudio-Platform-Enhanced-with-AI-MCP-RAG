import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CertificationManagementRepository } from '../../ports/certification-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { DeleteCertificationRequest } from '../../../domain/models/certification.model';

@Injectable({ providedIn: 'root' })
export class DeleteCertificationUseCase {
  private repo = inject(CertificationManagementRepository);

  execute(request: DeleteCertificationRequest): Observable<ApiResultOf<void>> {
    return this.repo.deleteCertification(request);
  }
}
