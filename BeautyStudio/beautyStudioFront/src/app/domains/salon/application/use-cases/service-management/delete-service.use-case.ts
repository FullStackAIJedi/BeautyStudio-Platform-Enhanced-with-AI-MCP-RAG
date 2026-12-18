import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ServiceManagementRepository } from '../../ports/service-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { DeleteServiceRequest } from '../../../domain/models/service-management.model';

@Injectable({ providedIn: 'root' })
export class DeleteServiceUseCase {
  private repo = inject(ServiceManagementRepository);

  execute(request: DeleteServiceRequest): Observable<ApiResultOf<void>> {
    return this.repo.deleteService(request);
  }
}
