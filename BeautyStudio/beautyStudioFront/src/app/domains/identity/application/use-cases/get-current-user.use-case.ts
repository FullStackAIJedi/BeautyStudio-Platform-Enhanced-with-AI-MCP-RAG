import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { IdentityRepository } from '../interfaces/identity.repository';
import { User } from '../../domain/models/user.model';

@Injectable({
  providedIn: 'root',
})
export class GetCurrentUserUseCase {
  private readonly repository = inject(IdentityRepository);

  execute(): Observable<User> {
    return this.repository.getCurrentUser();
  }
}
