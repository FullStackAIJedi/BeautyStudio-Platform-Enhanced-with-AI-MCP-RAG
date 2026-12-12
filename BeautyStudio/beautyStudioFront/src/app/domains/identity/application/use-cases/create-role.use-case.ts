import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { RoleRepository } from '../ports/role-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { CreateRoleRequest } from '../../domain/models/role.model';

@Injectable({ providedIn: 'root' })
export class CreateRoleUseCase {
  private repo = inject(RoleRepository);

  execute(request: CreateRoleRequest): Observable<ApiResultOf<number>> {
    return this.repo.createRole(request);
  }
}
