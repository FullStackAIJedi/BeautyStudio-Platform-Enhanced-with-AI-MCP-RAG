import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ServiceManagementRepository } from '../../ports/service-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { ServicesPagedResultDto } from '../../../infrastructure/api/dtos/service-management.dto';
import { ServicePaginationRequest } from '../../../domain/models/service-management.model';

@Injectable({ providedIn: 'root' })
export class GetServicesUseCase {
  private repo = inject(ServiceManagementRepository);

  execute(request: ServicePaginationRequest): Observable<ApiResultOf<ServicesPagedResultDto>> {
    return this.repo.getServices(request);
  }
}
