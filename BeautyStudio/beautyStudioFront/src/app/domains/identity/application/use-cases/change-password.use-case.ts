import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { IdentityRepository } from '../interfaces/identity.repository';
import { ChangePasswordRequestDto } from '../../infrastructure/api/dtos/change-password-request.dto';

@Injectable({
  providedIn: 'root',
})
export class ChangePasswordUseCase {
  private readonly repository = inject(IdentityRepository);

  execute(request: ChangePasswordRequestDto): Observable<void> {
    return this.repository.changePassword(request);
  }
}
