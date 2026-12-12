import { Injectable, inject } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { BaseHttpService } from '../../../../core/http/base-http.service';
import { API_CONFIG } from '../../../../core/http/api.config';
import { ApiResult, ApiResultOf } from '../../../../core/http/contracts/api-result.model';
import { LoginRequestDto } from './dtos/login-request.dto';
import { RegisterClientRequestDto } from './dtos/register-client-request.dto';
import { ChangePasswordRequestDto } from './dtos/change-password-request.dto';
import { AuthResponseDto } from './dtos/auth-response.dto';
import { CurrentUserResponseDto } from './dtos/current-user-response.dto';
import { EditProfileRequestDto } from './dtos/edit-profile-request.dto';
import { UserResponseDto } from './dtos/user-response.dto';

@Injectable({
  providedIn: 'root',
})
export class IdentityAuthApi {
  private readonly http = inject(BaseHttpService);
  private readonly baseUrl = API_CONFIG.identity;

  /**
   * Register a new client.
   */
  registerClient(request: RegisterClientRequestDto): Observable<ApiResultOf<AuthResponseDto>> {
    return this.http.post<AuthResponseDto>(`${this.baseUrl}/register-client`, request);
  }

  /**
   * Login user.
   */
  login(request: LoginRequestDto): Observable<ApiResultOf<AuthResponseDto>> {
    return this.http.post<AuthResponseDto>(`${this.baseUrl}/login`, request);
  }

  /**
   * Logout current user.
   */
  logout(): Observable<ApiResult> {
    return this.http.post<void, object>(`${this.baseUrl}/logout`, {});
  }

  /**
   * Change current user's password.
   */
  changePassword(request: ChangePasswordRequestDto): Observable<ApiResult> {
    return this.http.post<void>(`${this.baseUrl}/change-password`, request);
  }

  /**
   * Updates the current user's profile information.
   *
   * @param request - Profile information to update.
   * @returns An observable containing the updated user profile or API errors.
   */
  editProfile(request: EditProfileRequestDto): Observable<ApiResultOf<UserResponseDto>> {
    return this.http.put<UserResponseDto>(`${this.baseUrl}/edit-profile`, request);
  }

  /**
   * Get currently authenticated user.
   */
  getCurrentUser(): Observable<ApiResultOf<CurrentUserResponseDto>> {
    return this.http.get<CurrentUserResponseDto>(`${this.baseUrl}/me`).pipe(
      tap((response) => {
        //console.log('RAW /me API RESPONSE:', response);
        //console.log('RAW /me JSON:', JSON.stringify(response, null, 2));
      }),
    );
  }

  /**
   * Get CSRF token.
   */
  getCsrfToken(): Observable<ApiResultOf<string>> {
    return this.http.get<string>(`${this.baseUrl}/csrf-token`);
  }
}
