import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { RoleRepository } from '../ports/role-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';

@Injectable({ providedIn: 'root' })
export class DeleteRoleUseCase {
  private repo = inject(RoleRepository);

  execute(id: number): Observable<ApiResultOf<number>> {
    return this.repo.deleteRole(id);
  }
}
