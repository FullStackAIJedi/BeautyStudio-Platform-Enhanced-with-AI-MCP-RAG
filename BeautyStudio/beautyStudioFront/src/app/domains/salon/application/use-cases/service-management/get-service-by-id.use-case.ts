import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ServiceManagementRepository } from '../../ports/service-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { ServiceDto } from '../../../infrastructure/api/dtos/service-management.dto';

@Injectable({ providedIn: 'root' })
export class GetServiceByIdUseCase {
  private repo = inject(ServiceManagementRepository);

  execute(id: number): Observable<ApiResultOf<ServiceDto>> {
    return this.repo.getServiceById(id);
  }
}
