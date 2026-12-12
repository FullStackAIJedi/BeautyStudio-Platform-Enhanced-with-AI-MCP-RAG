import { Injectable, computed, inject, signal } from '@angular/core';
import {
  Observable,
  of,
  shareReplay,
  tap,
  catchError,
  finalize,
  throwError,
  switchMap,
  map,
  Subject,
} from 'rxjs';
import { LoginUseCase } from '../../application/use-cases/login.use-case';
import { LogoutUseCase } from '../../application/use-cases/logout.use-case';
import { GetCurrentUserUseCase } from '../../application/use-cases/get-current-user.use-case';
import { RegisterClientUseCase } from '../../application/use-cases/register-client.use-case';
import { ChangePasswordUseCase } from '../../application/use-cases/change-password.use-case';
import { EditProfileUseCase } from '../../application/use-cases/edit-profile.use-case';

import { CurrentUserProvider } from '../../application/ports/current-user.port';
import { AuthSessionPort, AUTH_SESSION_PORT } from '../../application/ports/auth-session.port';

import { User } from '../../domain/models/user.model';

import { LoginRequestDto } from '../../infrastructure/api/dtos/login-request.dto';
import { RegisterClientRequestDto } from '../../infrastructure/api/dtos/register-client-request.dto';
import { ChangePasswordRequestDto } from '../../infrastructure/api/dtos/change-password-request.dto';
import { EditProfileRequestDto } from '../../infrastructure/api/dtos/edit-profile-request.dto';
import { ROLE_LEVELS, RoleName } from '../../domain/models/role.model';
import { STORAGE_PORT } from 'src/app/core/local-storage/storage.port';

type AuthStatus = 'idle' | 'loading' | 'authenticated' | 'anonymous';

interface AuthState {
  user: User | null;
  status: AuthStatus;
  error: string | null;
}

@Injectable({ providedIn: 'root' })
export class AuthStore extends CurrentUserProvider {
  private readonly loginUseCase = inject(LoginUseCase);
  private readonly logoutUseCase = inject(LogoutUseCase);
  private readonly editProfileUseCase = inject(EditProfileUseCase);
  private readonly getCurrentUserUseCase = inject(GetCurrentUserUseCase);
  private readonly registerClientUseCase = inject(RegisterClientUseCase);
  private readonly storage = inject(STORAGE_PORT);
  private readonly changePasswordUseCase = inject(ChangePasswordUseCase);
  private readonly session: AuthSessionPort = inject(AUTH_SESSION_PORT);

  private readonly _state = signal<AuthState>({ user: null, status: 'idle', error: null });
  private inFlightMe$: Observable<User> | null = null;

  // --- Reads ---
  readonly state = this._state.asReadonly();
  override readonly user = computed(() => this._state().user);
  readonly status = computed(() => this._state().status);
  readonly loading = computed(() => this.status() === 'loading');
  override readonly isAuthenticated = computed(() => this.status() === 'authenticated');
  readonly isInitialized = computed(() => this.status() !== 'idle');
  //readonly roles = computed(() => this.user()?.roles ?? []);
  readonly error = computed(() => this._state().error);
  readonly updatingProfile = signal(false);

  private pendingRole: { roleName: string; roleLevel: number } | null = null;

  //event rxjs
  //private readonly profileUpdatedSubject = new Subject<void>();
  //readonly profileUpdated$ = this.profileUpdatedSubject.asObservable();

  // --- Bootstrap (за provideAppInitializer) ---
  initialize(): Observable<User | null> {
    if (this.isInitialized()) return of(this._state().user);

    const cached = this.session.load();
    this._state.set({
      user: cached?.user ?? null,
      status: cached ? 'authenticated' : 'loading',
      error: null,
    });

    return this.loadCurrentUserObservable().pipe(catchError(() => of(null)));
  }

  loadCurrentUser(): void {
    if (this._state().status === 'authenticated') return;
    this.loadCurrentUserObservable().subscribe({ error: () => void 0 });
  }

  login(request: LoginRequestDto): Observable<User> {
    this._state.update((s) => ({ ...s, status: 'loading', error: null }));

    return this.loginUseCase.execute(request).pipe(
      tap((auth) => {
        this.pendingRole = { roleName: auth.roleName, roleLevel: auth.roleLevel };
        this.inFlightMe$ = null;
      }),
      switchMap(() => this.loadCurrentUserObservable()),
      tap((user) => {
        const primaryRole = user.roles?.[0];

        this.storage.set<number>('auth.currentUserId', user.id);

        this.storage.set('auth.currentUser', {
          userId: user.id,
          roles: user.roles ?? [],
          roleId: primaryRole?.roleId ?? null,
          roleName: primaryRole?.role?.name ?? this.pendingRole?.roleName ?? null,
          roleLevel: primaryRole?.role?.roleLevel ?? this.pendingRole?.roleLevel ?? null,
        });
      }),
      catchError((err) => {
        this.pendingRole = null;
        const msg = err?.error?.errors?.[0] ?? err?.message ?? 'Login failed.';
        this._state.set({ user: null, status: 'anonymous', error: msg });
        return throwError(() => err);
      }),
    );
  }

  logout(onSuccess?: () => void): void {
    this.logoutUseCase.execute().subscribe({
      next: () => {
        this.session.clear();
        this._state.set({ user: null, status: 'anonymous', error: null });
        this.pendingRole = null;
        this.inFlightMe$ = null;
        onSuccess?.();
      },
      error: (error) => {
        console.error('[AuthStore] logout error:', error);
        this.session.clear();
        this._state.set({
          user: null,
          status: 'anonymous',
          error: error.message ?? 'Logout failed.',
        });
      },
    });
  }

  refreshCurrentUser(): void {
    this.loadCurrentUserObservable().subscribe({
      error: (error) => {
        console.error('[AuthStore] Failed to refresh current user:', error);
      },
    });
  }

  updateProfile(request: EditProfileRequestDto, onSuccess?: (callback: () => void) => void): void {
    if (this.updatingProfile()) return;
    this.updatingProfile.set(true);
    this._state.update((s) => ({ ...s, error: null }));

    this.editProfileUseCase.execute(request).subscribe({
      next: () => {
        this._state.update((state) => {
          if (!state.user) return { ...state, error: null };
          const updated: User = {
            ...state.user,
            firstName: request.firstName,
            lastName: request.lastName,
            phoneNumber: request.phoneNumber,
            avatar: request.avatar,
            email: request.email,
            userName: request.userName,
          };
          this.session.save({
            user: updated,
            roleName: this.pendingRole?.roleName ?? null,
            roleLevel: this.pendingRole?.roleLevel ?? null,
            issuedAt: Date.now(),
          });
          return { ...state, user: updated, error: null };
        });
        this.updatingProfile.set(false);
        onSuccess?.(() => {});
      },
      error: (error) => {
        this._state.update((s) => ({
          ...s,
          error: error.message ?? 'Profile update failed.',
        }));
        this.updatingProfile.set(false);
      },
    });
  }

  registerClient(request: RegisterClientRequestDto, onSuccess?: () => void): void {
    this._state.update((s) => ({
      ...s,
      status: 'loading',
      error: null,
    }));

    this.registerClientUseCase.execute(request).subscribe({
      next: () => {
        this._state.update((s) => ({
          ...s,
          status: 'anonymous',
          error: null,
        }));

        onSuccess?.();
      },

      error: (error) => {
        this._state.update((s) => ({
          ...s,
          status: 'anonymous',
          error: error.error?.errors?.[0] ?? error.message ?? 'Registration failed.',
        }));
      },
    });
  }

  changePassword(request: ChangePasswordRequestDto): void {
    this.changePasswordUseCase.execute(request).subscribe({
      next: () => this._state.update((s) => ({ ...s, error: null })),
      error: (error) =>
        this._state.update((s) => ({
          ...s,
          error: error.message ?? 'Password change failed.',
        })),
    });
  }

  private loadCurrentUserObservable(): Observable<User> {
    if (this.inFlightMe$) return this.inFlightMe$;

    this._state.update((s) => ({
      ...s,
      status: s.user ? s.status : 'loading',
      error: null,
    }));

    this.inFlightMe$ = this.getCurrentUserUseCase.execute().pipe(
      map((user) => this.enrichWithRole(user)),
      tap((user) => {
        this._state.set({ user, status: 'authenticated', error: null });

        const primaryRole = user.roles?.[0]?.role;
        this.session.save({
          user,
          roleName: primaryRole?.name ?? this.pendingRole?.roleName ?? null,
          roleLevel: primaryRole?.roleLevel ?? this.pendingRole?.roleLevel ?? null,
          issuedAt: Date.now(),
        });

        this.pendingRole = null;
      }),
      catchError((err) => {
        this.pendingRole = null;
        this.session.clear();
        this._state.set({ user: null, status: 'anonymous', error: null });
        return throwError(() => err);
      }),
      finalize(() => {
        this.inFlightMe$ = null;
      }),
      shareReplay({ bufferSize: 1, refCount: false }),
    );

    return this.inFlightMe$;
  }

  private enrichWithRole(user: User): User {
    if (user.roles?.length) return user;

    const cached = this.session.load();
    const roleName = this.pendingRole?.roleName ?? cached?.roleName ?? null;
    const roleLevel = this.pendingRole?.roleLevel ?? cached?.roleLevel ?? null;
    if (!roleName) return user;

    return {
      ...user,
      roles: [
        {
          userId: user.id,
          roleId: 0,
          role: {
            id: 0,
            name: roleName as RoleName,
            roleLevel: roleLevel ?? ROLE_LEVELS[roleName as RoleName] ?? 0,
            description: null,
          },
        },
      ],
    };
  }
}
