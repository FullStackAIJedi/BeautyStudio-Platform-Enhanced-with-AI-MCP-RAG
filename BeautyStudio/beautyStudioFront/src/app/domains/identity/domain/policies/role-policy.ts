import { RoleName, ROLE_LEVELS } from '../models/role.model';
import { User } from '../models/user.model';

export class RolePolicy {
  static maxRoleLevel(user: User | null): number {
    if (!user) return 0;
    return Math.max(0, ...user.roles.map((r) => r.role?.roleLevel ?? 0));
  }

  static roleNames(user: User | null): RoleName[] {
    if (!user) return [];
    return user.roles.map((r) => r.role?.name).filter((n): n is RoleName => !!n);
  }

  static hasRole(user: User | null, role: RoleName): boolean {
    return this.roleNames(user).includes(role);
  }

  static hasAnyRole(user: User | null, ...roles: RoleName[]): boolean {
    return roles.some((r) => this.hasRole(user, r));
  }

  static isAtLeast(user: User | null, role: RoleName): boolean {
    return this.maxRoleLevel(user) >= ROLE_LEVELS[role];
  }

  static isAtLeastLevel(user: User | null, level: number): boolean {
    return this.maxRoleLevel(user) >= level;
  }

  static hasAnyRoleLevel(user: User | null, ...levels: number[]): boolean {
    if (!user) return false;

    return user.roles.some((userRole) => levels.includes(userRole.role?.roleLevel ?? -1));
  }

  static hasNoRoleLevel(user: User | null, ...levels: number[]): boolean {
    return !this.hasAnyRoleLevel(user, ...levels);
  }
}
