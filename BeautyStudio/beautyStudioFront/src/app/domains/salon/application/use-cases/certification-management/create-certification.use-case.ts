import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CertificationManagementRepository } from '../../ports/certification-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { CreateCertificationRequest } from '../../../domain/models/certification.model';

@Injectable({ providedIn: 'root' })
export class CreateCertificationUseCase {
  private repo = inject(CertificationManagementRepository);

  execute(request: CreateCertificationRequest): Observable<ApiResultOf<number>> {
    return this.repo.createCertification(request);
  }
}
