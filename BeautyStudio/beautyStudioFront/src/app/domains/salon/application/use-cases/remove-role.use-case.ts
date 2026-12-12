import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { UserManagementRepository } from '../ports/user-management-repository.port';
import { RemoveRoleRequest } from '../../domain/models/managed-user.model';

@Injectable({ providedIn: 'root' })
export class RemoveRoleUseCase {
  private repo = inject(UserManagementRepository);
  execute(req: RemoveRoleRequest): Observable<void> {
    return this.repo.removeRole(req);
  }
}
