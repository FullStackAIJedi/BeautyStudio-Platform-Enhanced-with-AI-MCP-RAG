import { Injectable, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';

import { GetServicesUseCase } from '../../application/use-cases/service-management/get-services.use-case';
import { GetServiceByIdUseCase } from '../../application/use-cases/service-management/get-service-by-id.use-case';
import { CreateServiceUseCase } from '../../application/use-cases/service-management/create-service.use-case';
import { EditServiceUseCase } from '../../application/use-cases/service-management/edit-service.use-case';
import { DeleteServiceUseCase } from '../../application/use-cases/service-management/delete-service.use-case';

import { ServiceDto } from '../../infrastructure/api/dtos/service-management.dto';
import {
  CreateServiceRequest,
  DeleteServiceRequest,
  EditServiceRequest,
  ServicePaginationRequest,
} from '../../domain/models/service-management.model';

import { GetServiceEmployeesUseCase } from '../../application/use-cases/employee-management/get-service-employees.use-case';
import { EmployeeOutputDto } from '../../infrastructure/api/dtos/employee-output.dto';

@Injectable({ providedIn: 'root' })
export class ServiceManagementStore {
  private getServicesUseCase = inject(GetServicesUseCase);
  private getServiceByIdUseCase = inject(GetServiceByIdUseCase);
  private createServiceUseCase = inject(CreateServiceUseCase);
  private editServiceUseCase = inject(EditServiceUseCase);
  private getServiceEmployeesUseCase = inject(GetServiceEmployeesUseCase);
  private deleteServiceUseCase = inject(DeleteServiceUseCase);

  readonly services = signal<ServiceDto[]>([]);
  readonly selectedService = signal<ServiceDto | null>(null);

  readonly serviceEmployees = signal<Record<number, EmployeeOutputDto[]>>({});
  readonly employeesLoading = signal<number | null>(null);
  readonly employeesErrors = signal<Record<number, string>>({});

  readonly currentPage = signal(1);
  readonly pageSize = signal(10);
  readonly totalCount = signal(0);
  readonly totalPages = signal(0);
  readonly hasNextPage = signal(false);
  readonly search = signal('');

  readonly isLoading = signal(false);
  readonly error = signal<string | null>(null);

  loadServices(append = false, onLoaded?: () => void): void {
    if (this.isLoading()) {
      return;
    }

    this.isLoading.set(true);
    this.error.set(null);

    const request: ServicePaginationRequest = {
      page: this.currentPage(),
      pageSize: this.pageSize(),
      search: this.search(),
    };

    this.getServicesUseCase
      .execute(request)
      .pipe(
        finalize(() => {
          this.isLoading.set(false);
          onLoaded?.();
        }),
      )
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));

            if (!append) {
              this.services.set([]);
            }

            this.hasNextPage.set(false);
            return;
          }

          const result = response.data;

          this.services.update((current) => (append ? [...current, ...result.data] : result.data));

          this.currentPage.set(result.page);
          this.pageSize.set(result.pageSize ?? 10);
          this.hasNextPage.set(result.hasNextPage);

          this.totalCount.set(this.services().length + (result.hasNextPage ? 1 : 0));

          this.totalPages.set(result.hasNextPage ? result.page + 1 : result.page);
        },
        error: () => {
          this.error.set('Failed to load services');

          if (!append) {
            this.services.set([]);
          }

          this.hasNextPage.set(false);
        },
      });
  }

  loadMoreServices(): void {
    if (this.isLoading() || !this.hasNextPage()) {
      return;
    }

    this.currentPage.update((page) => page + 1);
    this.loadServices(true);
  }

  loadServiceById(id: number): void {
    if (this.isLoading()) {
      return;
    }

    this.isLoading.set(true);
    this.error.set(null);

    this.getServiceByIdUseCase
      .execute(id)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            this.selectedService.set(null);
            return;
          }

          this.selectedService.set(response.data);
        },
        error: () => {
          this.error.set('Failed to load service');
          this.selectedService.set(null);
        },
      });
  }

  changePage(page: number): void {
    if (page < 1 || page > this.totalPages() || page === this.currentPage() || this.isLoading()) {
      return;
    }

    this.currentPage.set(page);
    this.loadServices();
  }

  setSearch(value: string): void {
    this.search.set(value);
    this.currentPage.set(1);
    this.hasNextPage.set(false);
    this.services.set([]);

    this.loadServices();
  }

  createService(request: CreateServiceRequest, onSuccess?: () => void): void {
    if (this.isLoading()) {
      return;
    }

    this.isLoading.set(true);
    this.error.set(null);

    let created = false;

    this.createServiceUseCase
      .execute(request)
      .pipe(
        finalize(() => {
          this.isLoading.set(false);

          if (created) {
            this.currentPage.set(1);

            this.loadServices(false, onSuccess);
          }
        }),
      )
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            return;
          }

          created = true;
        },
        error: () => {
          this.error.set('Failed to create service');
        },
      });
  }

  editService(request: EditServiceRequest, onSuccess?: () => void): void {
    if (this.isLoading()) {
      return;
    }

    this.isLoading.set(true);
    this.error.set(null);

    let editSucceeded = false;

    this.editServiceUseCase
      .execute(request)
      .pipe(
        finalize(() => {
          this.isLoading.set(false);

          if (editSucceeded) {
            this.loadServices(false, onSuccess);
          }
        }),
      )
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            return;
          }

          editSucceeded = true;
        },
        error: () => {
          this.error.set('Failed to edit service');
        },
      });
  }

  deleteService(request: DeleteServiceRequest, onSuccess?: () => void): void {
    if (this.isLoading()) {
      return;
    }

    this.isLoading.set(true);
    this.error.set(null);

    let deleteSucceeded = false;

    this.deleteServiceUseCase
      .execute(request)
      .pipe(
        finalize(() => {
          this.isLoading.set(false);

          if (deleteSucceeded) {
            this.loadServices(false, onSuccess);
          }
        }),
      )
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            return;
          }

          deleteSucceeded = true;

          const isLastItemOnPage = this.services().length <= 1;

          if (this.currentPage() > 1 && isLastItemOnPage) {
            this.currentPage.set(this.currentPage() - 1);
          }
        },
        error: () => {
          this.error.set('Failed to delete service');
        },
      });
  }

  loadServiceEmployees(serviceId: number): void {
    if (this.serviceEmployees()[serviceId] !== undefined) {
      return;
    }

    if (this.employeesLoading() === serviceId) {
      return;
    }

    this.employeesLoading.set(serviceId);

    this.employeesErrors.update((current) => {
      const updated = { ...current };
      delete updated[serviceId];
      return updated;
    });

    this.getServiceEmployeesUseCase
      .execute(serviceId)
      .pipe(finalize(() => this.employeesLoading.set(null)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.employeesErrors.update((current) => ({
              ...current,
              [serviceId]: response.errors?.join(', ') || 'Failed to load employees.',
            }));
            return;
          }

          this.serviceEmployees.update((current) => ({
            ...current,
            [serviceId]: response.data ?? [],
          }));
        },
        error: () => {
          this.employeesErrors.update((current) => ({
            ...current,
            [serviceId]: 'Failed to load employees for this service.',
          }));
        },
      });
  }
}
