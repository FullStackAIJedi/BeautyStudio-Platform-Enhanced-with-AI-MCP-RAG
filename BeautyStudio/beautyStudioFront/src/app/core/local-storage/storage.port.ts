import { InjectionToken } from '@angular/core';

export interface StoragePort {
  get<T>(key: string): T | null;
  set<T>(key: string, value: T): void;
  remove(key: string): void;
}

export const STORAGE_PORT = new InjectionToken<StoragePort>('StoragePort');
