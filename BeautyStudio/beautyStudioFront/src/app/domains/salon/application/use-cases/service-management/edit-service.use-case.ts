import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ServiceManagementRepository } from '../../ports/service-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { EditServiceRequest } from '../../../domain/models/service-management.model';

@Injectable({ providedIn: 'root' })
export class EditServiceUseCase {
  private repo = inject(ServiceManagementRepository);

  execute(request: EditServiceRequest): Observable<ApiResultOf<number>> {
    console.log('EditServiceRequest', request);
    return this.repo.editService(request);
  }
}
