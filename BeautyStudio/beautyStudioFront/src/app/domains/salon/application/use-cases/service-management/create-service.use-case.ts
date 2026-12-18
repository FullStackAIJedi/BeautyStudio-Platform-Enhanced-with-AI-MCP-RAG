import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ServiceManagementRepository } from '../../ports/service-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { CreateServiceRequest } from '../../../domain/models/service-management.model';

@Injectable({ providedIn: 'root' })
export class CreateServiceUseCase {
  private repo = inject(ServiceManagementRepository);

  execute(request: CreateServiceRequest): Observable<ApiResultOf<number>> {
    return this.repo.createService(request);
  }
}
