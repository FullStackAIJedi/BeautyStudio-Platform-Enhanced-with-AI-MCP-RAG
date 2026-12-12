import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { BaseHttpService } from 'src/app/core/http/base-http.service';
import { API_CONFIG } from 'src/app/core/http/api.config';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { PagedResult } from 'src/app/shared/pagination/paged-result';
import { RoleDto, CreateRoleRequestDto, EditRoleRequestDto } from './dtos/role.dto';
import {
  RolePaginationRequest,
  CreateRoleRequest,
  EditRoleRequest,
} from '../../domain/models/role.model';
import { HttpParams } from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class RoleApi {
  private readonly http = inject(BaseHttpService);
  private readonly baseUrl = `${API_CONFIG.identity}/roles`;

  getRoles(request: RolePaginationRequest): Observable<ApiResultOf<PagedResult<RoleDto>>> {
    const params = new HttpParams()
      .set('page', request.page.toString())
      .set('pageSize', request.pageSize.toString())
      .set('search', request.search ?? '');

    return this.http.get<PagedResult<RoleDto>>(this.baseUrl, params);
  }

  createRole(request: CreateRoleRequest): Observable<ApiResultOf<number>> {
    const dto: CreateRoleRequestDto = {
      name: request.name,
      description: request.description ?? null,
    };
    return this.http.post<number, CreateRoleRequestDto>(this.baseUrl, dto);
  }

  editRole(request: EditRoleRequest): Observable<ApiResultOf<number>> {
    const dto: EditRoleRequestDto = {
      id: request.id,
      name: request.name,
      description: request.description ?? null,
    };
    return this.http.put<number, EditRoleRequestDto>(`${this.baseUrl}/${request.id}`, dto);
  }

  deleteRole(id: number): Observable<ApiResultOf<number>> {
    return this.http.delete<number>(`${this.baseUrl}/${id}`);
  }
}
