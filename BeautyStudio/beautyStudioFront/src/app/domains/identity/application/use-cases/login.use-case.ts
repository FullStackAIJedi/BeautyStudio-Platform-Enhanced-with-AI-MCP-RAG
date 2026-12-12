import { Injectable, inject } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { LoginRequestDto } from '../../infrastructure/api/dtos/login-request.dto';
import { AuthResponseDto } from '../../infrastructure/api/dtos/auth-response.dto';
import { IdentityRepositoryImpl } from '../../infrastructure/repositories/IdentityRepositoryImpl';

@Injectable({ providedIn: 'root' })
export class LoginUseCase {
  private readonly repository = inject(IdentityRepositoryImpl);

  execute(request: LoginRequestDto): Observable<AuthResponseDto> {
    return this.repository.login(request).pipe(
      //tap((result) => console.log('result', result))
    );
  }
}
