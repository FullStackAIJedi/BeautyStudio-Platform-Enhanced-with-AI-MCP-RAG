import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { UserManagementRepository } from '../ports/user-management-repository.port';
import { ManagedUser } from '../../domain/models/managed-user.model';

@Injectable({ providedIn: 'root' })
export class GetUserByIdUseCase {
  private repo = inject(UserManagementRepository);
  execute(id: number): Observable<ManagedUser> {
    return this.repo.getUserById(id);
  }
}
