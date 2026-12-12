import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { IdentityRepository } from '../interfaces/identity.repository';
import { RegisterClientRequestDto } from '../../infrastructure/api/dtos/register-client-request.dto';

@Injectable({
  providedIn: 'root',
})
export class RegisterClientUseCase {
  private readonly repository = inject(IdentityRepository);

  execute(request: RegisterClientRequestDto): Observable<void> {
    return this.repository.registerClient(request);
  }
}
