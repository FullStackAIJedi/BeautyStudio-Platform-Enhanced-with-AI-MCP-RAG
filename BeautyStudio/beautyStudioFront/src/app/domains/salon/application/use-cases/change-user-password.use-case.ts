import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { UserManagementRepository } from '../ports/user-management-repository.port';
import { ChangePasswordRequest } from '../../domain/models/role-actions.model';

@Injectable({ providedIn: 'root' })
export class ChangePasswordUseCase {
  private repo = inject(UserManagementRepository);
  execute(req: ChangePasswordRequest): Observable<void> {
    return this.repo.changePassword(req);
  }
}
