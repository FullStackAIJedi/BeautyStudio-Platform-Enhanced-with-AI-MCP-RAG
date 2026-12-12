import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { UserManagementRepository } from '../ports/user-management-repository.port';
import { VerifyEmailRequest } from '../../domain/models/role-actions.model';

@Injectable({ providedIn: 'root' })
export class VerifyEmailUseCase {
  private repo = inject(UserManagementRepository);
  execute(req: VerifyEmailRequest): Observable<void> {
    return this.repo.verifyEmail(req);
  }
}
