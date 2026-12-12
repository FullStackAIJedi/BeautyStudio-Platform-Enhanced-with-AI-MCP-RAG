import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';
import { ROLE_LEVELS, RoleName } from '../../domain/models/role.model';
import { IdentityRepository } from '../../application/interfaces/identity.repository';
import { LoginCredentials } from '../../application/models/login-credentials.model';
import { User } from '../../domain/models/user.model';
import { UserRole } from '../../domain/models/user-role.model';
import { IdentityAuthApi } from '../api/identity-auth.api';
import { LoginRequestDto } from '../api/dtos/login-request.dto';
import { RegisterClientRequestDto } from '../api/dtos/register-client-request.dto';
import { ChangePasswordRequestDto } from '../api/dtos/change-password-request.dto';
import { EditProfileRequestDto } from '../api/dtos/edit-profile-request.dto';
import { AuthResponseDto } from '../api/dtos/auth-response.dto';
import { CurrentUserResponseDto } from '../api/dtos/current-user-response.dto';
import { UserResponseDto } from '../api/dtos/user-response.dto';

@Injectable({ providedIn: 'root' })
export class IdentityRepositoryImpl extends IdentityRepository {
  private readonly api = inject(IdentityAuthApi);

  override login(credentials: LoginCredentials): Observable<AuthResponseDto> {
    const request: LoginRequestDto = {
      email: credentials.email,
      password: credentials.password,
    };

    return this.api.login(request).pipe(
      map((response) => {
        if (!response.succeeded || !response.data) {
          throw new Error(response.errors?.[0] ?? 'Login failed');
        }
        return response.data;
      }),
    );
  }

  override logout(): Observable<void> {
    return this.api.logout().pipe(map(() => undefined));
  }

  override getCurrentUser(): Observable<User> {
    return this.api.getCurrentUser().pipe(
      map((response) => {
        if (!response.data) {
          throw new Error('No current user');
        }
        return this.mapUser(response.data);
      }),
    );
  }

  override registerClient(request: RegisterClientRequestDto): Observable<void> {
    return this.api.registerClient(request).pipe(map(() => undefined));
  }

  override changePassword(request: ChangePasswordRequestDto): Observable<void> {
    return this.api.changePassword(request).pipe(map(() => undefined));
  }

  override editProfile(request: EditProfileRequestDto): Observable<void> {
    return this.api.editProfile(request).pipe(map(() => undefined));
  }

  override getCsrfToken(): Observable<string> {
    return this.api.getCsrfToken().pipe(map((response) => response.data ?? ''));
  }

  private mapUser(dto: CurrentUserResponseDto | UserResponseDto): User {
    const userId = Number('id' in dto ? dto.id : dto.userId);
    return {
      id: userId,
      email: dto.email,
      avatar: dto.avatar,
      userName: dto.userName,
      firstName: dto.firstName,
      lastName: dto.lastName,
      phoneNumber: dto.phoneNumber ?? '',
      createdAt: dto.createdAt ?? '',
      updatedAt: dto.updatedAt ?? null,
      lastLoginAt: dto.lastLoginAt ?? null,
      isActive: dto.isActive ?? true,
      isBlocked: dto.isBlocked ?? false,
      emailVerified: dto.emailVerified ?? false,
      phoneVerified: dto.phoneVerified ?? false,
      roles: (dto.roles ?? []).flatMap((roleName) => this.mapRole(userId, roleName)),
    };
  }

  private mapRole(userId: number, roleName: string): UserRole[] {
    if (!(roleName in ROLE_LEVELS)) {
      console.warn(`[Identity] Unknown role from API: "${roleName}"`);
      return [];
    }
    const name = roleName as RoleName;
    return [
      {
        userId,
        roleId: 0,
        role: {
          id: 0,
          name,
          roleLevel: ROLE_LEVELS[name],
          description: null,
        },
      },
    ];
  }
}
