import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { UserManagementStore } from '../../stores/user-management.store';
import { ManagedUserDto } from '../../../infrastructure/api/dtos/managed-user.dto';
import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';
import { ButtonComponent } from 'src/app/shared/ui/button/button.component';
import { PaginationComponent } from 'src/app/shared/ui/pagination/pagination.component';
import { ROLES } from 'src/app/shared/roles';

interface RoleOption {
  id: number;
  name: string;
}

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    FormsModule,
    ModalComponent,
    ButtonComponent,
    PaginationComponent,
  ],
  templateUrl: './user-management.component.html',
  styleUrl: './user-management.component.scss',
})
export class UserManagementComponent implements OnInit {
  readonly store = inject(UserManagementStore);

  search = '';

  readonly activeUser = signal<ManagedUserDto | null>(null);
  readonly modalOpen = signal(false);

  // Assign Role nested modal
  readonly assignModalOpen = signal(false);
  readonly assignRoleId = signal<number | null>(null);
  readonly assignSubmitting = signal(false);
  readonly assignError = signal<string | null>(null);

  // Remove Role nested modal
  readonly removeModalOpen = signal(false);
  readonly removeRoleId = signal<number | null>(null);
  readonly removeSubmitting = signal(false);
  readonly removeError = signal<string | null>(null);

  // Change Password nested modal
  readonly passwordModalOpen = signal(false);
  readonly passwordForm = signal({
    currentPassword: '',
    newPassword: '',
    confirmNewPassword: '',
  });
  readonly passwordSubmitting = signal(false);
  readonly passwordError = signal<string | null>(null);

  readonly roleOptions: RoleOption[] = ROLES;

  private readonly searchSubject = new Subject<string>();

  readonly circleModalConfig: ModalConfig = {
    shape: 'circle',
    circleSize: 'lg',
    size: 'md',
    background: '#f5f0fa',
    color: '#2a1a3e',
    borderRadius: '50%',
    padding: '48px',
  };

  readonly formModalConfig: ModalConfig = {
    size: 'sm',
    shape: 'rectangle',
    borderRadius: '16px',
    background: '#fff',
    color: '#2a1a3e',
    padding: '32px',
  };

  constructor() {
    this.searchSubject
      .pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed())
      .subscribe((value) => {
        this.store.usersSearch.set(value);
        this.store.usersCurrentPage.set(1);
        this.store.loadUsers();
      });
  }

  ngOnInit(): void {
    this.store.loadUsers();
  }

  // Search
  onSearch(event: Event): void {
    const input = event.target as HTMLInputElement;

    this.search = input.value;
    this.searchSubject.next(input.value);
  }

  // Pagination - same logic as Employee Management
  onPageChange(page: number): void {
    if (
      page < 1 ||
      page === this.store.usersCurrentPage() ||
      (page > this.store.usersCurrentPage() && !this.store.usersHasNextPage())
    ) {
      return;
    }

    this.store.usersCurrentPage.set(page);
    this.store.loadUsers();
  }

  get filteredUsers(): ManagedUserDto[] {
    return this.store.users();
  }

  // User modal
  openUserModal(user: ManagedUserDto): void {
    this.activeUser.set(user);
    this.modalOpen.set(true);
  }

  closeUserModal(): void {
    this.modalOpen.set(false);
    this.activeUser.set(null);
    this.assignModalOpen.set(false);
    this.removeModalOpen.set(false);
    this.passwordModalOpen.set(false);

    this.resetAssignForm();
    this.resetRemoveForm();
    this.resetPasswordForm();
  }

  // Verify Email
  onVerifyEmail(): void {
    const user = this.activeUser();

    if (!user) return;

    this.store.verifyEmail(user.id, () => {
      this.closeUserModal();
      this.store.loadUsers();
    });
  }

  // Verify Phone
  onVerifyPhone(): void {
    const user = this.activeUser();

    if (!user) return;

    this.store.verifyPhone(user.id, () => {
      this.closeUserModal();
      this.store.loadUsers();
    });
  }

  // Assign Role
  openAssignModal(): void {
    this.resetAssignForm();
    this.assignModalOpen.set(true);
  }

  closeAssignModal(): void {
    this.assignModalOpen.set(false);
    this.resetAssignForm();
  }

  updateAssignRoleId(value: number | null): void {
    this.assignRoleId.set(value);
    this.assignError.set(null);
  }

  submitAssignRole(): void {
    const user = this.activeUser();
    const roleId = this.assignRoleId();

    if (!user) return;

    if (roleId === null) {
      this.assignError.set('Please select a role.');
      return;
    }

    if (roleId === user.roleLevel) {
      this.assignError.set('This user already has this role.');
      return;
    }

    this.assignSubmitting.set(true);

    this.store.assignRole(user.id, roleId, () => {
      this.assignSubmitting.set(false);
      this.closeAssignModal();
      this.closeUserModal();
    });
  }

  private resetAssignForm(): void {
    this.assignRoleId.set(null);
    this.assignError.set(null);
    this.assignSubmitting.set(false);
  }

  // Remove Role
  openRemoveModal(): void {
    this.resetRemoveForm();
    this.removeModalOpen.set(true);
  }

  closeRemoveModal(): void {
    this.removeModalOpen.set(false);
    this.resetRemoveForm();
  }

  submitRemoveRole(): void {
    const user = this.activeUser();

    if (!user) return;

    if (!user.roleLevel) {
      this.removeError.set('This user does not have an assigned role.');
      return;
    }

    this.removeSubmitting.set(true);

    this.store.removeRole(user.id, user.roleLevel, () => {
      this.removeSubmitting.set(false);
      this.closeRemoveModal();
      this.closeUserModal();
    });
  }

  private resetRemoveForm(): void {
    this.removeRoleId.set(null);
    this.removeError.set(null);
    this.removeSubmitting.set(false);
  }

  // Change Password
  openPasswordModal(): void {
    this.resetPasswordForm();
    this.passwordModalOpen.set(true);
  }

  closePasswordModal(): void {
    this.passwordModalOpen.set(false);
    this.resetPasswordForm();
  }

  updatePasswordField(
    field: 'currentPassword' | 'newPassword' | 'confirmNewPassword',
    value: string,
  ): void {
    this.passwordForm.update((form) => ({
      ...form,
      [field]: value,
    }));

    this.passwordError.set(null);
  }

  submitChangePassword(): void {
    const user = this.activeUser();

    if (!user) return;

    const { currentPassword, newPassword, confirmNewPassword } = this.passwordForm();

    if (!currentPassword || !newPassword || !confirmNewPassword) {
      this.passwordError.set('All fields are required.');
      return;
    }

    if (newPassword !== confirmNewPassword) {
      this.passwordError.set('New password and confirmation do not match.');
      return;
    }

    if (newPassword.length < 6) {
      this.passwordError.set('New password must be at least 6 characters.');
      return;
    }

    this.passwordSubmitting.set(true);

    this.store.changeUserPassword(user.id, currentPassword, newPassword, confirmNewPassword, () => {
      this.passwordSubmitting.set(false);
      this.closePasswordModal();
      this.closeUserModal();
    });
  }

  private resetPasswordForm(): void {
    this.passwordForm.set({
      currentPassword: '',
      newPassword: '',
      confirmNewPassword: '',
    });

    this.passwordError.set(null);
    this.passwordSubmitting.set(false);
  }
}
