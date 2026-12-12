import { Injectable, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { GetRolesUseCase } from '../../application/use-cases/get-roles.use-case';
import { CreateRoleUseCase } from '../../application/use-cases/create-role.use-case';
import { EditRoleUseCase } from '../../application/use-cases/edit-role.use-case';
import { DeleteRoleUseCase } from '../../application/use-cases/delete-role.use-case';
import {
  RolePaginationRequest,
  CreateRoleRequest,
  EditRoleRequest,
} from '../../domain/models/role.model';
import { RoleDto } from '../../infrastructure/api/dtos/role.dto';

@Injectable({ providedIn: 'root' })
export class RoleManagementStore {
  private getRolesUseCase = inject(GetRolesUseCase);
  private createRoleUseCase = inject(CreateRoleUseCase);
  private editRoleUseCase = inject(EditRoleUseCase);
  private deleteRoleUseCase = inject(DeleteRoleUseCase);

  readonly roles = signal<RoleDto[]>([]);
  readonly currentPage = signal(1);
  readonly pageSize = signal(10);
  readonly totalCount = signal(0);
  readonly totalPages = signal(0);
  readonly hasNextPage = signal(false);
  readonly search = signal('');
  readonly isLoading = signal(false);
  readonly error = signal<string | null>(null);

  loadRoles(): void {
    this.isLoading.set(true);
    this.error.set(null);

    const request: RolePaginationRequest = {
      page: this.currentPage(),
      pageSize: this.pageSize(),
      search: this.search(),
    };

    this.getRolesUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            this.roles.set([]);
            return;
          }
          const result = response.data;
          console.log('getRolesUseCase', result, response);
          this.roles.set(result.data);
          this.currentPage.set(result.page);
          this.pageSize.set(result.pageSize);
          this.totalCount.set(result.totalCount);
          this.totalPages.set(result.totalPages);
          this.hasNextPage.set(result.hasNextPage);
        },
        error: () => {
          this.error.set('Failed to load roles');
          this.roles.set([]);
        },
      });
  }

  changePage(page: number): void {
    if (page < 1 || page > this.totalPages() || page === this.currentPage()) return;
    this.currentPage.set(page);
    this.loadRoles();
  }

  setSearch(value: string): void {
    this.search.set(value);
    this.currentPage.set(1);
    this.loadRoles();
  }

  createRole(request: CreateRoleRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.createRoleUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (res) => {
          if (!res.succeeded) {
            this.error.set(res.errors.join(', '));
            return;
          }
          this.loadRoles();
          onSuccess?.();
        },
        error: () => this.error.set('Failed to create role'),
      });
  }

  editRole(request: EditRoleRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.editRoleUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (res) => {
          if (!res.succeeded) {
            this.error.set(res.errors.join(', '));
            return;
          }
          this.loadRoles();
          onSuccess?.();
        },
        error: () => this.error.set('Failed to edit role'),
      });
  }

  deleteRole(id: number, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.deleteRoleUseCase
      .execute(id)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (res) => {
          if (!res.succeeded) {
            this.error.set(res.errors.join(', '));
            return;
          }
          this.loadRoles();
          onSuccess?.();
        },
        error: () => this.error.set('Failed to delete role'),
      });
  }
}
