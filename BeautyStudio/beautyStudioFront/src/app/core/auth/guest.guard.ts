import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { toObservable } from '@angular/core/rxjs-interop';
import { filter, map, take } from 'rxjs';
import { AuthStore } from '../../domains/identity/presentation/stores/auth.store';

export const guestGuard: CanActivateFn = () => {
  const auth = inject(AuthStore);
  const router = inject(Router);

  if (!auth.isInitialized()) {
    auth.loadCurrentUser();
  }

  return toObservable(auth.status).pipe(
    filter((status) => status !== 'idle' && status !== 'loading'),
    take(1),
    map((status) => {
      if (status === 'authenticated') return router.createUrlTree(['/profile']);
      return true;
    }),
  );
};
