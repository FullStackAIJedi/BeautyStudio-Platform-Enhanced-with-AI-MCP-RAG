import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { IdentityRepository } from '../interfaces/identity.repository';

@Injectable({
  providedIn: 'root',
})
export class GetCsrfTokenUseCase {
  private readonly repository = inject(IdentityRepository);

  execute(): Observable<string> {
    return this.repository.getCsrfToken();
  }
}
