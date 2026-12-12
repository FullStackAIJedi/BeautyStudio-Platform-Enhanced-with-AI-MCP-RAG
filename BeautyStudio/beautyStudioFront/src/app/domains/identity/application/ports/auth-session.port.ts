import { InjectionToken } from '@angular/core';
import { User } from '../../domain/models/user.model';

export interface AuthSessionSnapshot {
  user: User;
  roleName: string | null;
  roleLevel: number | null;
  issuedAt: number;
}

export interface AuthSessionPort {
  load(): AuthSessionSnapshot | null;
  save(snapshot: AuthSessionSnapshot): void;
  clear(): void;
}

export const AUTH_SESSION_PORT = new InjectionToken<AuthSessionPort>('AuthSessionPort');
