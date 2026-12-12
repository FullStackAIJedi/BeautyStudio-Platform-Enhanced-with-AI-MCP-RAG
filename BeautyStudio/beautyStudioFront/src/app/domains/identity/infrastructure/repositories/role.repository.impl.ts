import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { RoleRepository } from '../../application/ports/role-repository.port';
import { RoleApi } from '../api/role.api';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { PagedResult } from 'src/app/shared/pagination/paged-result';
import {
  RolePaginationRequest,
  CreateRoleRequest,
  EditRoleRequest,
} from '../../domain/models/role.model';
import { RoleDto } from '../api/dtos/role.dto';

@Injectable({ providedIn: 'root' })
export class RoleRepositoryImpl extends RoleRepository {
  private api = inject(RoleApi);

  getRoles(request: RolePaginationRequest): Observable<ApiResultOf<PagedResult<RoleDto>>> {
    return this.api.getRoles(request);
  }

  createRole(request: CreateRoleRequest): Observable<ApiResultOf<number>> {
    return this.api.createRole(request);
  }

  editRole(request: EditRoleRequest): Observable<ApiResultOf<number>> {
    return this.api.editRole(request);
  }

  deleteRole(id: number): Observable<ApiResultOf<number>> {
    return this.api.deleteRole(id);
  }
}
