import { Injectable, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { GetCertificationsUseCase } from '../../application/use-cases/certification-management/get-certifications.use-case';
import { CreateCertificationUseCase } from '../../application/use-cases/certification-management/create-certification.use-case';
import { EditCertificationUseCase } from '../../application/use-cases/certification-management/edit-certification.use-case';
import { DeleteCertificationUseCase } from '../../application/use-cases/certification-management/delete-certification.use-case';
import { GetEmployeeCertificationsByIdUseCase } from '../../application/use-cases/certification-management/get-employee-certifications-by-id.use-case';
import {
  CertificationPaginationRequest,
  CreateCertificationRequest,
  EditCertificationRequest,
  DeleteCertificationRequest,
} from '../../domain/models/certification.model';

import {
  CertificationDto,
  EmployeeCertificationOutputDto,
} from '../../infrastructure/api/dtos/certification-management.dto';

@Injectable({ providedIn: 'root' })
export class CertificationManagementStore {
  private getCertificationsUseCase = inject(GetCertificationsUseCase);
  private createCertificationUseCase = inject(CreateCertificationUseCase);
  private editCertificationUseCase = inject(EditCertificationUseCase);
  private deleteCertificationUseCase = inject(DeleteCertificationUseCase);
  private getEmployeeCertificationsByIdUseCase = inject(GetEmployeeCertificationsByIdUseCase);

  // General certifications
  readonly certifications = signal<CertificationDto[]>([]);
  readonly currentPage = signal(1);
  readonly pageSize = signal(10);
  readonly totalCount = signal(0);
  readonly totalPages = signal(0);
  readonly hasNextPage = signal(false);
  readonly search = signal('');

  // Employee certifications
  readonly employeeCertifications = signal<EmployeeCertificationOutputDto[]>([]);
  readonly employeeCurrentPage = signal(1);
  readonly employeePageSize = signal(10);
  readonly employeeHasNextPage = signal(false);
  readonly employeeSearch = signal('');

  readonly isLoading = signal(false);
  readonly error = signal<string | null>(null);

  // Loads the general paginated certifications list.
  loadCertifications(): void {
    this.isLoading.set(true);
    this.error.set(null);

    const request: CertificationPaginationRequest = {
      page: this.currentPage(),
      pageSize: this.pageSize(),
      search: this.search(),
    };

    this.getCertificationsUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            this.certifications.set([]);
            return;
          }

          const result = response.data;

          this.certifications.set(result.data);
          this.currentPage.set(result.page);
          this.pageSize.set(result.pageSize ?? 10);
          this.hasNextPage.set(result.hasNextPage);
          this.totalCount.set(result.data.length + (result.hasNextPage ? 1 : 0));
          this.totalPages.set(result.hasNextPage ? result.page + 1 : result.page);
        },
        error: () => {
          this.error.set('Failed to load certifications');
          this.certifications.set([]);
        },
      });
  }

  // Loads paginated certifications belonging to a specific employee.
  loadEmployeeCertifications(employeeId: number): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.getEmployeeCertificationsByIdUseCase
      .execute(employeeId, this.employeeCurrentPage(), this.employeeSearch())
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            this.employeeCertifications.set([]);
            this.employeeHasNextPage.set(false);
            return;
          }

          const result = response.data;

          this.employeeCertifications.set(result.data);
          this.employeeCurrentPage.set(result.page);
          this.employeePageSize.set(result.pageSize ?? 10);
          this.employeeHasNextPage.set(result.hasNextPage);
        },
        error: () => {
          this.error.set('Failed to load employee certifications');
          this.employeeCertifications.set([]);
          this.employeeHasNextPage.set(false);
        },
      });
  }

  // Changes the employee certifications page.
  changeEmployeePage(employeeId: number, page: number): void {
    if (
      page < 1 ||
      page === this.employeeCurrentPage() ||
      this.isLoading() ||
      (page > this.employeeCurrentPage() && !this.employeeHasNextPage())
    ) {
      return;
    }

    this.employeeCurrentPage.set(page);
    this.loadEmployeeCertifications(employeeId);
  }

  // Searches employee certifications.
  setEmployeeSearch(employeeId: number, value: string): void {
    this.employeeSearch.set(value);
    this.employeeCurrentPage.set(1);
    this.loadEmployeeCertifications(employeeId);
  }

  // Changes the general certifications page.
  changePage(page: number): void {
    if (page < 1 || page > this.totalPages() || page === this.currentPage()) {
      return;
    }

    this.currentPage.set(page);
    this.loadCertifications();
  }

  // Searches the general certifications list.
  setSearch(value: string): void {
    this.search.set(value);
    this.currentPage.set(1);
    this.loadCertifications();
  }

  // Creates a certification.
  createCertification(request: CreateCertificationRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.createCertificationUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            return;
          }

          this.loadEmployeeCertifications(request.employeeId);
          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to create certification');
        },
      });
  }

  // Edits a certification and keeps the current employee page.
  editCertification(request: EditCertificationRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.editCertificationUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            return;
          }

          this.loadEmployeeCertifications(request.employeeId);
          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to edit certification');
        },
      });
  }

  // Deletes a certification and moves back if the current page becomes empty.
  deleteCertification(request: DeleteCertificationRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.deleteCertificationUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            return;
          }

          const currentPage = this.employeeCurrentPage();
          const isLastItemOnPage =
            this.employeeCertifications().length <= request.certificationIds.length;

          if (currentPage > 1 && isLastItemOnPage) {
            this.employeeCurrentPage.set(currentPage - 1);
          }

          this.loadEmployeeCertifications(request.employeeId);
          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to delete certification');
        },
      });
  }
}
