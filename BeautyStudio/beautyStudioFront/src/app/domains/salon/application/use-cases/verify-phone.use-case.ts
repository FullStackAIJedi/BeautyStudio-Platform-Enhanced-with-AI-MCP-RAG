import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { UserManagementRepository } from '../ports/user-management-repository.port';
import { VerifyPhoneRequest } from '../../domain/models/role-actions.model';

@Injectable({ providedIn: 'root' })
export class VerifyPhoneUseCase {
  private repo = inject(UserManagementRepository);
  execute(req: VerifyPhoneRequest): Observable<void> {
    return this.repo.verifyPhone(req);
  }
}
