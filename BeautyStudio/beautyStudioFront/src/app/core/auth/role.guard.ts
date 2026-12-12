import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { PermissionService } from '../../domains/identity/application/services/permission.service';
import { RoleName } from '../../domains/identity/domain/models/role.model';

interface RoleGuardOptions {
  minRole?: RoleName;
  roles?: RoleName[];
}

export const roleGuard = (options: RoleGuardOptions): CanActivateFn => {
  return () => {
    const perm = inject(PermissionService);
    const router = inject(Router);

    let allowed = false;
    if (options.minRole) allowed = perm.isAtLeast(options.minRole);
    if (options.roles?.length) allowed = allowed || perm.hasAnyRole(...options.roles);
    if (!options.minRole && !options.roles?.length) allowed = true;

    return allowed ? true : router.createUrlTree(['/profile']);
  };
};
