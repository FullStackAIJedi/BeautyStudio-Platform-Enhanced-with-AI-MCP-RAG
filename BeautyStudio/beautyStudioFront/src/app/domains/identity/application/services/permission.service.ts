import { Injectable, computed, inject } from '@angular/core';
import { RolePolicy } from '../../domain/policies/role-policy';
import { RoleName } from '../../domain/models/role.model';
import { CurrentUserProvider } from '../ports/current-user.port';

@Injectable({ providedIn: 'root' })
export class PermissionService {
  private readonly currentUser = inject(CurrentUserProvider);

  readonly maxRoleLevel = computed(() => RolePolicy.maxRoleLevel(this.currentUser.user()));
  readonly roleNames = computed(() => RolePolicy.roleNames(this.currentUser.user()));

  hasRole(role: RoleName): boolean {
    return RolePolicy.hasRole(this.currentUser.user(), role);
  }

  hasAnyRole(...roles: RoleName[]): boolean {
    return RolePolicy.hasAnyRole(this.currentUser.user(), ...roles);
  }

  isAtLeast(role: RoleName): boolean {
    return RolePolicy.isAtLeast(this.currentUser.user(), role);
  }

  isAtLeastLevel(level: number): boolean {
    return RolePolicy.isAtLeastLevel(this.currentUser.user(), level);
  }

  isBoss(): boolean {
    return this.isAtLeast('Boss');
  }

  isManagerOrAbove(): boolean {
    return this.isAtLeast('Salon Manager');
  }

  isStylistOrAbove(): boolean {
    return this.isAtLeast('Stylist');
  }

  hasAnyRoleLevel(...levels: number[]): boolean {
    return RolePolicy.hasAnyRoleLevel(this.currentUser.user(), ...levels);
  }

  hasNoRoleLevel(...levels: number[]): boolean {
    return RolePolicy.hasNoRoleLevel(this.currentUser.user(), ...levels);
  }
}
