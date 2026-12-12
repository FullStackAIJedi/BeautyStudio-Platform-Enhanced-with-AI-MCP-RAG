import { Signal } from '@angular/core';
import { User } from '../../domain/models/user.model';

export abstract class CurrentUserProvider {
  abstract readonly user: Signal<User | null>;
  abstract readonly isAuthenticated: Signal<boolean>;
}
