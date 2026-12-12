import { Observable } from 'rxjs';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { PagedResult } from 'src/app/shared/pagination/paged-result';
import {
  RolePaginationRequest,
  CreateRoleRequest,
  EditRoleRequest,
} from '../../domain/models/role.model';
import { RoleDto } from '../../infrastructure/api/dtos/role.dto';

export abstract class RoleRepository {
  abstract getRoles(request: RolePaginationRequest): Observable<ApiResultOf<PagedResult<RoleDto>>>;
  abstract createRole(request: CreateRoleRequest): Observable<ApiResultOf<number>>;
  abstract editRole(request: EditRoleRequest): Observable<ApiResultOf<number>>;
  abstract deleteRole(id: number): Observable<ApiResultOf<number>>;
}
