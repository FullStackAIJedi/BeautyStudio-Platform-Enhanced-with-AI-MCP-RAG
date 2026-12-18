import { Injectable, inject } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { BaseHttpService } from 'src/app/core/http/base-http.service';
import { API_CONFIG } from 'src/app/core/http/api.config';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';

import {
  CreateServiceRequestDto,
  EditServiceRequestDto,
  ServiceDto,
  ServicesPagedResultDto,
} from './dtos/service-management.dto';
import {
  CreateServiceRequest,
  DeleteServiceRequest,
  EditServiceRequest,
  ServicePaginationRequest,
} from '../../domain/models/service-management.model';
import { EmployeeOutputDto } from './dtos/employee-output.dto';

@Injectable({ providedIn: 'root' })
export class ServiceManagementApi {
  private readonly http = inject(BaseHttpService);
  private readonly baseUrl = `${API_CONFIG.salon}/services`;

  getServiceEmployees(serviceId: number): Observable<ApiResultOf<EmployeeOutputDto[]>> {
    return this.http.get<EmployeeOutputDto[]>(
      `${API_CONFIG.salon}/employees/${serviceId}/employees`,
    );
  }

  getServices(request: ServicePaginationRequest): Observable<ApiResultOf<ServicesPagedResultDto>> {
    const params = new HttpParams()
      .set('page', request.page.toString())
      .set('pageSize', request.pageSize.toString())
      .set('search', request.search ?? '');

    return this.http.get<ServicesPagedResultDto>(`${this.baseUrl}`, params);
  }

  getServiceById(id: number): Observable<ApiResultOf<ServiceDto>> {
    return this.http.get<ServiceDto>(`${this.baseUrl}/${id}`);
  }

  createService(request: CreateServiceRequest): Observable<ApiResultOf<number>> {
    const dto: CreateServiceRequestDto = {
      name: request.name,
      description: request.description,
      categoryId: request.categoryId,
      locationId: request.locationId,
      price: request.price,
      durationMinutes: request.durationMinutes,
      isAvailable: request.isAvailable,
    };

    return this.http.post<number, CreateServiceRequestDto>(this.baseUrl, dto);
  }

  editService(request: EditServiceRequest): Observable<ApiResultOf<number>> {
    const dto: EditServiceRequestDto = {
      id: request.id,
      name: request.name,
      description: request.description,
      categoryId: request.categoryId,
      locationId: request.locationId,
      locationServiceId: request.locationServiceId,
      isAvailable: request.isAvailable,
      price: request.price,
      durationMinutes: request.durationMinutes,
    };
    return this.http.put<number, EditServiceRequestDto>(`${this.baseUrl}/${request.id}`, dto);
  }

  deleteService(request: DeleteServiceRequest): Observable<ApiResultOf<void>> {
    return this.http.delete<void>(`${this.baseUrl}/${request.id}`);
  }
}
