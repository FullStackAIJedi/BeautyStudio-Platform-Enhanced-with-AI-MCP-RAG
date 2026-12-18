import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { CategoryManagementStore } from '../../stores/category-management.store';

import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';

import { ButtonComponent } from 'src/app/shared/ui/button/button.component';
import { PaginationComponent } from 'src/app/shared/ui/pagination/pagination.component';
import { CategoryDto } from '../../../infrastructure/api/dtos/category-management.dto';
import {
  CreateCategoryRequest,
  EditCategoryRequest,
} from '../../../domain/models/category-management.model';

@Component({
  selector: 'app-category-management',
  standalone: true,
  imports: [CommonModule, FormsModule, ModalComponent, ButtonComponent, PaginationComponent],
  templateUrl: './category-management.component.html',
  styleUrl: './category-management.component.scss',
})
export class CategoryManagementComponent implements OnInit {
  readonly store = inject(CategoryManagementStore);

  readonly modalOpen = signal(false);
  readonly modalMode = signal<'create' | 'edit'>('create');
  readonly editingCategory = signal<CategoryDto | null>(null);
  readonly modalError = signal<string | null>(null);

  readonly deleteModalOpen = signal(false);
  readonly categoryToDelete = signal<CategoryDto | null>(null);

  search = '';

  private readonly searchSubject = new Subject<string>();

  readonly formModalConfig: ModalConfig = {
    size: 'sm',
    shape: 'rectangle',
    borderRadius: '16px',
    background: '#fff',
    color: '#2a1a3e',
    padding: '32px',
  };

  readonly deleteModalConfig: ModalConfig = {
    size: 'sm',
    shape: 'rectangle',
    borderRadius: '16px',
    background: '#fff',
    color: '#2a1a3e',
    padding: '32px',
  };

  form = signal({
    name: '',
    description: '',
    isActive: true,
  });

  constructor() {
    this.searchSubject
      .pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed())
      .subscribe((value) => this.store.setSearch(value));
  }

  ngOnInit(): void {
    this.store.loadCategories();
  }

  onSearch(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.search = input.value;
    this.searchSubject.next(input.value);
  }

  onPageChange(page: number): void {
    this.store.changePage(page);
  }

  openCreateModal(): void {
    this.modalMode.set('create');
    this.editingCategory.set(null);

    this.form.set({
      name: '',
      description: '',
      isActive: true,
    });

    this.modalError.set(null);
    this.store.error.set(null);
    this.modalOpen.set(true);
  }

  openEditModal(category: CategoryDto): void {
    this.modalMode.set('edit');
    this.editingCategory.set(category);

    this.form.set({
      name: category.name,
      description: category.description,
      isActive: category.isActive,
    });

    this.modalError.set(null);
    this.store.error.set(null);
    this.modalOpen.set(true);
  }

  closeModal(): void {
    this.modalOpen.set(false);
    this.editingCategory.set(null);
    this.modalError.set(null);
  }

  updateField(field: 'name' | 'description' | 'isActive', value: string | boolean): void {
    this.form.update((current) => ({
      ...current,
      [field]: value,
    }));

    this.modalError.set(null);
  }

  submit(): void {
    const f = this.form();

    if (!f.name.trim()) {
      this.modalError.set('Name is required.');
      return;
    }

    if (!f.description.trim()) {
      this.modalError.set('Description is required.');
      return;
    }

    if (this.modalMode() === 'create') {
      const request: CreateCategoryRequest = {
        name: f.name.trim(),
        description: f.description.trim(),
        isActive: f.isActive,
      };

      this.store.createCategory(request, () => this.closeModal());
    } else {
      const category = this.editingCategory();

      if (!category) {
        return;
      }

      const request: EditCategoryRequest = {
        id: category.id,
        name: f.name.trim(),
        description: f.description.trim(),
        isActive: f.isActive,
      };

      this.store.editCategory(request, () => this.closeModal());
    }
  }

  openDeleteModal(category: CategoryDto): void {
    this.categoryToDelete.set(category);
    this.store.error.set(null);
    this.deleteModalOpen.set(true);
  }

  closeDeleteModal(): void {
    this.deleteModalOpen.set(false);
    this.categoryToDelete.set(null);
  }

  confirmDeleteCategory(): void {
    const category = this.categoryToDelete();

    if (!category) {
      return;
    }

    this.store.deleteCategory({ id: category.id }, () => this.closeDeleteModal());
  }
}
