import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { RoleRepository } from '../ports/role-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { EditRoleRequest } from '../../domain/models/role.model';

@Injectable({ providedIn: 'root' })
export class EditRoleUseCase {
  private repo = inject(RoleRepository);

  execute(request: EditRoleRequest): Observable<ApiResultOf<number>> {
    return this.repo.editRole(request);
  }
}
