import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CertificationManagementRepository } from '../../ports/certification-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { EditCertificationRequest } from '../../../domain/models/certification.model';

@Injectable({ providedIn: 'root' })
export class EditCertificationUseCase {
  private repo = inject(CertificationManagementRepository);

  execute(request: EditCertificationRequest): Observable<ApiResultOf<number>> {
    return this.repo.editCertification(request);
  }
}
