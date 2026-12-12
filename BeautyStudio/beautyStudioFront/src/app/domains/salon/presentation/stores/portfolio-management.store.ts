import { Injectable, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';

import {
  PortfolioPaginationRequest,
  CreatePortfolioItemRequest,
  EditPortfolioItemRequest,
  DeletePortfolioItemRequest,
} from '../../domain/models/portfolio-management.model';

import { PortfolioItemDto } from '../../infrastructure/api/dtos/portfolio-management.dto';
import { GetPortfolioItemsUseCase } from 'src/app/domains/identity/application/use-cases/portfolio-management/get-portfolio-items.use-case';
import { CreatePortfolioItemUseCase } from 'src/app/domains/identity/application/use-cases/portfolio-management/create-portfolio-item.use-case';
import { EditPortfolioItemUseCase } from 'src/app/domains/identity/application/use-cases/portfolio-management/edit-portfolio-item.use-case';
import { DeletePortfolioItemUseCase } from 'src/app/domains/identity/application/use-cases/portfolio-management/delete-portfolio-item.use-case';

@Injectable({
  providedIn: 'root',
})
export class PortfolioManagementStore {
  private readonly getPortfolioItemsUseCase = inject(GetPortfolioItemsUseCase);
  private readonly createPortfolioItemUseCase = inject(CreatePortfolioItemUseCase);
  private readonly editPortfolioItemUseCase = inject(EditPortfolioItemUseCase);
  private readonly deletePortfolioItemUseCase = inject(DeletePortfolioItemUseCase);

  readonly portfolioItems = signal<PortfolioItemDto[]>([]);

  readonly currentPage = signal(1);
  readonly pageSize = signal(10);

  readonly totalCount = signal(0);
  readonly totalPages = signal(0);
  readonly hasNextPage = signal(false);

  readonly search = signal('');

  readonly isLoading = signal(false);
  readonly error = signal<string | null>(null);

  // ======================================
  // GET PORTFOLIO ITEMS
  // ======================================

  loadPortfolioItems(employeeId: number): void {
    if (!employeeId) {
      this.error.set('Employee ID is missing');
      this.portfolioItems.set([]);
      return;
    }

    this.isLoading.set(true);
    this.error.set(null);

    const request: PortfolioPaginationRequest = {
      page: this.currentPage(),
      pageSize: this.pageSize(),
      search: this.search(),
    };

    this.getPortfolioItemsUseCase
      .execute(employeeId, request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            this.portfolioItems.set([]);
            return;
          }

          const result = response.data;

          this.portfolioItems.set(result.data);
          this.currentPage.set(result.page);
          this.pageSize.set(result.pageSize ?? 10);
          this.hasNextPage.set(result.hasNextPage);

          this.totalCount.set(result.data.length + (result.hasNextPage ? 1 : 0));

          this.totalPages.set(result.hasNextPage ? result.page + 1 : result.page);
        },
        error: () => {
          this.error.set('Failed to load portfolio items');
          this.portfolioItems.set([]);
        },
      });
  }

  // ======================================
  // PAGINATION
  // ======================================

  changePage(page: number, employeeId: number): void {
    if (
      page < 1 ||
      page === this.currentPage() ||
      (page > this.currentPage() && !this.hasNextPage())
    ) {
      return;
    }

    this.currentPage.set(page);
    this.loadPortfolioItems(employeeId);
  }

  // ======================================
  // SEARCH
  // ======================================

  setSearch(value: string, employeeId: number): void {
    this.search.set(value);
    this.currentPage.set(1);
    this.loadPortfolioItems(employeeId);
  }

  // ======================================
  // CREATE PORTFOLIO ITEM
  // ======================================

  createPortfolioItem(
    request: CreatePortfolioItemRequest,
    employeeId: number,
    onSuccess?: () => void,
  ): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.createPortfolioItemUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (res) => {
          if (!res.succeeded) {
            this.error.set(res.errors.join(', '));
            return;
          }

          this.loadPortfolioItems(employeeId);
          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to create portfolio item');
        },
      });
  }

  // ======================================
  // EDIT PORTFOLIO ITEM
  // ======================================

  editPortfolioItem(
    request: EditPortfolioItemRequest,
    employeeId: number,
    onSuccess?: () => void,
  ): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.editPortfolioItemUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (res) => {
          if (!res.succeeded) {
            this.error.set(res.errors.join(', '));
            return;
          }

          this.loadPortfolioItems(employeeId);
          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to edit portfolio item');
        },
      });
  }

  // ======================================
  // DELETE PORTFOLIO ITEM
  // ======================================

  deletePortfolioItem(
    request: DeletePortfolioItemRequest,
    employeeId: number,
    onSuccess?: () => void,
  ): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.deletePortfolioItemUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (res) => {
          if (!res.succeeded) {
            this.error.set(res.errors.join(', '));
            return;
          }

          this.loadPortfolioItems(employeeId);
          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to delete portfolio item');
        },
      });
  }
}
