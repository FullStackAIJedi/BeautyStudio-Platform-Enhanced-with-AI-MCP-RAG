import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { UserManagementRepository } from '../ports/user-management-repository.port';
import { AssignRoleRequest } from '../../domain/models/managed-user.model';

@Injectable({ providedIn: 'root' })
export class AssignRoleUseCase {
  private repo = inject(UserManagementRepository);
  execute(req: AssignRoleRequest): Observable<void> {
    return this.repo.assignRole(req);
  }
}
