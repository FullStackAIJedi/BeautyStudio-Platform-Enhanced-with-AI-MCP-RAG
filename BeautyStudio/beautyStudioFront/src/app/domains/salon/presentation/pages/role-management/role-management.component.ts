import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';
import { ButtonComponent } from 'src/app/shared/ui/button/button.component';
import { PaginationComponent } from 'src/app/shared/ui/pagination/pagination.component';
import { RoleManagementStore } from 'src/app/domains/identity/presentation/stores/role-management.store';
import { RoleDto } from 'src/app/domains/identity/infrastructure/api/dtos/role.dto';

@Component({
  selector: 'app-role-management',
  standalone: true,
  imports: [CommonModule, FormsModule, ModalComponent, ButtonComponent, PaginationComponent],
  templateUrl: './role-management.component.html',
  styleUrl: './role-management.component.scss',
})
export class RoleManagementComponent implements OnInit {
  readonly store = inject(RoleManagementStore);

  readonly modalOpen = signal(false);
  readonly modalMode = signal<'create' | 'edit'>('create');
  readonly editingRole = signal<RoleDto | null>(null);
  readonly modalError = signal<string | null>(null);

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

  form = signal({
    name: '',
    description: '',
  });

  constructor() {
    this.searchSubject
      .pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed())
      .subscribe((value) => this.store.setSearch(value));
  }

  ngOnInit(): void {
    this.store.loadRoles();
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
    this.editingRole.set(null);
    this.form.set({ name: '', description: '' });
    this.modalError.set(null);
    this.modalOpen.set(true);
  }

  openEditModal(role: RoleDto): void {
    this.modalMode.set('edit');
    this.editingRole.set(role);
    this.form.set({
      name: role.name,
      description: role.description ?? '',
    });
    this.modalError.set(null);
    this.modalOpen.set(true);
  }

  closeModal(): void {
    this.modalOpen.set(false);
    this.editingRole.set(null);
    this.modalError.set(null);
  }

  updateField(field: 'name' | 'description', value: string | number): void {
    this.form.update((f) => ({ ...f, [field]: value }));
    this.modalError.set(null);
  }

  submit(): void {
    const f = this.form();
    if (!f.name.trim()) {
      this.modalError.set('Name is required.');
      return;
    }

    if (this.modalMode() === 'create') {
      this.store.createRole(
        { name: f.name.trim(), description: f.description.trim() || null },
        () => this.closeModal(),
      );
    } else {
      const role = this.editingRole();
      if (!role) return;
      this.store.editRole(
        {
          id: role.id,
          name: f.name.trim(),
          description: f.description.trim() || null,
        },
        () => this.closeModal(),
      );
    }
  }

  deleteRole(role: RoleDto): void {
    if (!confirm(`Delete role "${role.name}"?`)) return;
    this.store.deleteRole(role.id);
  }
}
