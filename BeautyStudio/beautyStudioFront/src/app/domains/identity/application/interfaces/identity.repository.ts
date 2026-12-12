import { Observable } from 'rxjs';

import { User } from '../../domain/models/user.model';

import { LoginRequestDto } from '../../infrastructure/api/dtos/login-request.dto';
import { RegisterClientRequestDto } from '../../infrastructure/api/dtos/register-client-request.dto';
import { ChangePasswordRequestDto } from '../../infrastructure/api/dtos/change-password-request.dto';
import { AuthResponseDto } from '../../infrastructure/api/dtos/auth-response.dto';
import { EditProfileRequestDto } from '../../infrastructure/api/dtos/edit-profile-request.dto';

export abstract class IdentityRepository {
  abstract login(request: LoginRequestDto): Observable<AuthResponseDto>;
  abstract logout(): Observable<void>;
  abstract registerClient(request: RegisterClientRequestDto): Observable<void>;
  abstract changePassword(request: ChangePasswordRequestDto): Observable<void>;
  abstract editProfile(request: EditProfileRequestDto): Observable<void>;
  abstract getCurrentUser(): Observable<User>;
  abstract getCsrfToken(): Observable<string>;
}
