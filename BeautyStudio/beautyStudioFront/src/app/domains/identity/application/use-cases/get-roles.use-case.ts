import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { RoleRepository } from '../ports/role-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { PagedResult } from 'src/app/shared/pagination/paged-result';
import { RolePaginationRequest } from '../../domain/models/role.model';
import { RoleDto } from '../../infrastructure/api/dtos/role.dto';

@Injectable({ providedIn: 'root' })
export class GetRolesUseCase {
  private repo = inject(RoleRepository);

  execute(request: RolePaginationRequest): Observable<ApiResultOf<PagedResult<RoleDto>>> {
    return this.repo.getRoles(request);
  }
}
