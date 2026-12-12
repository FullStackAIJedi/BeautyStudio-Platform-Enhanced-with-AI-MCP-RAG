import { Injectable, inject } from '@angular/core';
import { AuthSessionPort, AuthSessionSnapshot } from '../../application/ports/auth-session.port';
import { STORAGE_PORT, StoragePort } from '../../../../core/local-storage/storage.port';

const KEY = 'identity.session';

@Injectable({ providedIn: 'root' })
export class LocalAuthSessionRepository implements AuthSessionPort {
  private readonly storage: StoragePort = inject(STORAGE_PORT);

  load(): AuthSessionSnapshot | null {
    return this.storage.get<AuthSessionSnapshot>(KEY);
  }
  save(snapshot: AuthSessionSnapshot): void {
    this.storage.set(KEY, snapshot);
  }
  clear(): void {
    this.storage.remove(KEY);
  }
}
