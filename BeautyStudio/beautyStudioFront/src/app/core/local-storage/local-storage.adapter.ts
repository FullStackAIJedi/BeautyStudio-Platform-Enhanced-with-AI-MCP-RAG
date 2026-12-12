import { Injectable, inject } from '@angular/core';
import { DOCUMENT } from '@angular/common';
import { StoragePort } from './storage.port';

@Injectable({ providedIn: 'root' })
export class LocalStorageAdapter implements StoragePort {
  private readonly doc = inject(DOCUMENT);
  private readonly prefix = 'bs:';
  private readonly version = 1;

  private get store(): Storage | null {
    try {
      return this.doc.defaultView?.localStorage ?? null;
    } catch {
      return null;
    }
  }

  get<T>(key: string): T | null {
    try {
      const raw = this.store?.getItem(this.prefix + key);
      if (!raw) return null;
      const parsed = JSON.parse(raw) as { v: number; data: T };
      return parsed.v === this.version ? parsed.data : null;
    } catch {
      return null;
    }
  }

  set<T>(key: string, value: T): void {
    try {
      this.store?.setItem(this.prefix + key, JSON.stringify({ v: this.version, data: value }));
    } catch {
      /* quota / private mode */
    }
  }

  remove(key: string): void {
    try {
      this.store?.removeItem(this.prefix + key);
    } catch {
      /* noop */
    }
  }
}
