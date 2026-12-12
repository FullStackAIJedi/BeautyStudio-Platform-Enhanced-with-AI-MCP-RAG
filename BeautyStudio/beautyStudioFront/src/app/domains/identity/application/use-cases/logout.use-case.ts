import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { IdentityRepository } from '../interfaces/identity.repository';

@Injectable({
  providedIn: 'root',
})
export class LogoutUseCase {
  private readonly repository = inject(IdentityRepository);

  execute(): Observable<void> {
    return this.repository.logout();
  }
}
