import { Observable } from 'rxjs';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import {
  ServiceDto,
  ServicesPagedResultDto,
} from '../../infrastructure/api/dtos/service-management.dto';
import {
  CreateServiceRequest,
  DeleteServiceRequest,
  EditServiceRequest,
  ServicePaginationRequest,
} from '../../domain/models/service-management.model';
import { EmployeeOutputDto } from '../../infrastructure/api/dtos/employee-output.dto';

export abstract class ServiceManagementRepository {
  abstract getServices(
    request: ServicePaginationRequest,
  ): Observable<ApiResultOf<ServicesPagedResultDto>>;

  abstract getServiceEmployees(serviceId: number): Observable<ApiResultOf<EmployeeOutputDto[]>>;
  abstract getServiceById(id: number): Observable<ApiResultOf<ServiceDto>>;
  abstract createService(request: CreateServiceRequest): Observable<ApiResultOf<number>>;
  abstract editService(request: EditServiceRequest): Observable<ApiResultOf<number>>;
  abstract deleteService(request: DeleteServiceRequest): Observable<ApiResultOf<void>>;
}
