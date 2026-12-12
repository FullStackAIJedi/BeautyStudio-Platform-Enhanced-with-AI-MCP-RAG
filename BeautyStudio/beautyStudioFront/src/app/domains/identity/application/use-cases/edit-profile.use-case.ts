import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { IdentityRepository } from '../interfaces/identity.repository';
import { EditProfileRequestDto } from '../../infrastructure/api/dtos/edit-profile-request.dto';

@Injectable({ providedIn: 'root' })
export class EditProfileUseCase {
  private readonly repository = inject(IdentityRepository);

  execute(request: EditProfileRequestDto): Observable<void> {
    return this.repository.editProfile(request);
  }
}
