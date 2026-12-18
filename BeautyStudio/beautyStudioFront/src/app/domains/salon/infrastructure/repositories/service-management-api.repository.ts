import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ServiceManagementRepository } from '../../application/ports/service-management-repository.port';
import { ServiceManagementApi } from '../api/service-management.api';

import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { ServiceDto, ServicesPagedResultDto } from '../api/dtos/service-management.dto';
import {
  CreateServiceRequest,
  DeleteServiceRequest,
  EditServiceRequest,
  ServicePaginationRequest,
} from '../../domain/models/service-management.model';
import { EmployeeOutputDto } from '../api/dtos/employee-output.dto';

@Injectable({ providedIn: 'root' })
export class ServiceManagementApiRepository extends ServiceManagementRepository {
  private api = inject(ServiceManagementApi);

  getServiceEmployees(serviceId: number): Observable<ApiResultOf<EmployeeOutputDto[]>> {
    return this.api.getServiceEmployees(serviceId);
  }

  getServices(request: ServicePaginationRequest): Observable<ApiResultOf<ServicesPagedResultDto>> {
    return this.api.getServices(request);
  }

  getServiceById(id: number): Observable<ApiResultOf<ServiceDto>> {
    return this.api.getServiceById(id);
  }

  createService(request: CreateServiceRequest): Observable<ApiResultOf<number>> {
    return this.api.createService(request);
  }

  editService(request: EditServiceRequest): Observable<ApiResultOf<number>> {
    return this.api.editService(request);
  }

  deleteService(request: DeleteServiceRequest): Observable<ApiResultOf<void>> {
    return this.api.deleteService(request);
  }
}
