import { Injectable, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';

import { GetCategoriesUseCase } from '../../application/use-cases/category-management/get-categories.use-case';
import { CreateCategoryUseCase } from '../../application/use-cases/category-management/create-category.use-case';
import { EditCategoryUseCase } from '../../application/use-cases/category-management/edit-category.use-case';
import { DeleteCategoryUseCase } from '../../application/use-cases/category-management/delete-category.use-case';

import {
  CategoryPaginationRequest,
  CreateCategoryRequest,
  EditCategoryRequest,
  DeleteCategoryRequest,
} from '../../domain/models/category-management.model';

import { CategoryDto } from '../../infrastructure/api/dtos/category-management.dto';

@Injectable({ providedIn: 'root' })
export class CategoryManagementStore {
  private getCategoriesUseCase = inject(GetCategoriesUseCase);
  private createCategoryUseCase = inject(CreateCategoryUseCase);
  private editCategoryUseCase = inject(EditCategoryUseCase);
  private deleteCategoryUseCase = inject(DeleteCategoryUseCase);

  readonly categories = signal<CategoryDto[]>([]);

  readonly currentPage = signal(1);
  readonly pageSize = signal(10);
  readonly totalCount = signal(0);
  readonly totalPages = signal(0);
  readonly hasNextPage = signal(false);
  readonly search = signal('');

  readonly isLoading = signal(false);
  readonly error = signal<string | null>(null);

  loadCategories(): void {
    this.isLoading.set(true);
    this.error.set(null);

    const request: CategoryPaginationRequest = {
      page: this.currentPage(),
      pageSize: this.pageSize(),
      search: this.search(),
    };

    this.getCategoriesUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            this.categories.set([]);
            this.hasNextPage.set(false);
            return;
          }

          const result = response.data;

          this.categories.set(result.data);
          this.currentPage.set(result.page);
          this.pageSize.set(result.pageSize ?? 10);
          this.hasNextPage.set(result.hasNextPage);
          this.totalCount.set(result.data.length + (result.hasNextPage ? 1 : 0));
          this.totalPages.set(result.hasNextPage ? result.page + 1 : result.page);
        },
        error: () => {
          this.error.set('Failed to load categories');
          this.categories.set([]);
          this.hasNextPage.set(false);
        },
      });
  }

  changePage(page: number): void {
    if (page < 1 || page > this.totalPages() || page === this.currentPage() || this.isLoading()) {
      return;
    }

    this.currentPage.set(page);
    this.loadCategories();
  }

  setSearch(value: string): void {
    this.search.set(value);
    this.currentPage.set(1);
    this.loadCategories();
  }

  createCategory(request: CreateCategoryRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.createCategoryUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            return;
          }

          this.currentPage.set(1);
          this.loadCategories();
          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to create category');
        },
      });
  }

  editCategory(request: EditCategoryRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.editCategoryUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            return;
          }

          this.loadCategories();
          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to edit category');
        },
      });
  }

  deleteCategory(request: DeleteCategoryRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.deleteCategoryUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            return;
          }

          const isLastItemOnPage = this.categories().length <= 1;

          if (this.currentPage() > 1 && isLastItemOnPage) {
            this.currentPage.set(this.currentPage() - 1);
          }

          this.loadCategories();
          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to delete category');
        },
      });
  }
}
