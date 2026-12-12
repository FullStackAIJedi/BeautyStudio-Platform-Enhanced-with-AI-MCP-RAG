import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { UserManagementStore } from '../../stores/user-management.store';
import { ManagedUserDto } from '../../../infrastructure/api/dtos/managed-user.dto';
import { RegisterEmployeeRequestDto } from '../../../infrastructure/api/dtos/register-employee-request.dto';

import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';
import { ButtonComponent } from 'src/app/shared/ui/button/button.component';
import { ROLES } from 'src/app/shared/roles';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { PaginationComponent } from 'src/app/shared/ui/pagination/pagination.component';

@Component({
  selector: 'app-employee-management',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    FormsModule,
    ModalComponent,
    ButtonComponent,
    PaginationComponent,
  ],
  templateUrl: './employee-management.component.html',
  styleUrl: './employee-management.component.scss',
})
export class EmployeeManagementComponent implements OnInit {
  readonly store = inject(UserManagementStore);
  //search = '';
  //readonly roleOptions = ROLES;
  readonly activeUser = signal<ManagedUserDto | null>(null);
  readonly modalOpen = signal(false);

  readonly circleModalConfig: ModalConfig = {
    shape: 'circle',
    circleSize: 'lg',
    size: 'md',
    background: '#ffffff',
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

  readonly assignModalOpen = signal(false);
  readonly assignRoleId = signal<number | null>(null);
  readonly assignError = signal<string | null>(null);
  readonly removeModalOpen = signal(false);
  readonly removeError = signal<string | null>(null);
  readonly passwordModalOpen = signal(false);
  readonly passwordForm = signal({
    currentPassword: '',
    newPassword: '',
    confirmNewPassword: '',
  });

  readonly passwordSubmitting = signal(false);
  readonly passwordError = signal<string | null>(null);
  readonly registerModalOpen = signal(false);
  readonly registerError = signal<string | null>(null);
  readonly registerForm = signal<RegisterEmployeeRequestDto>({
    firstName: '',
    lastName: '',
    userName: '',
    email: '',
    password: '',
    confirmPassword: '',
    phoneNumber: '',
    roleId: 0,
    avatar: '',
  });

  search = '';
  readonly roleOptions = ROLES;

  private readonly searchSubject = new Subject<string>();

  constructor() {
    this.searchSubject
      .pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed())
      .subscribe((value) => this.store.setSearch(value));
  }

  ngOnInit(): void {
    this.store.loadEmployees();
  }

  onSearch(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.search = input.value;
    this.searchSubject.next(input.value);
  }

  onPageChange(page: number): void {
    this.store.changePage(page);
  }

  onRoleChange(roleLevel: number | undefined): void {
    this.store.setRoleLevel(roleLevel);
  }

  // ngOnInit(): void {
  //   this.store.loadEmployees();
  // }

  get filteredUsers(): ManagedUserDto[] {
    const q = this.search.toLowerCase().trim();

    return this.store
      .employees()
      .filter(
        (user) =>
          `${user.firstName} ${user.lastName}`.toLowerCase().includes(q) ||
          user.email.toLowerCase().includes(q) ||
          (user.roleName ?? '').toLowerCase().includes(q),
      );
  }

  openUserModal(user: ManagedUserDto): void {
    this.activeUser.set(user);
    this.modalOpen.set(true);
  }

  closeUserModal(): void {
    this.modalOpen.set(false);

    this.assignModalOpen.set(false);
    this.removeModalOpen.set(false);
    this.passwordModalOpen.set(false);

    this.activeUser.set(null);

    this.assignRoleId.set(null);
    this.assignError.set(null);
    this.removeError.set(null);

    this.resetPasswordForm();
  }

  openAssignModal(): void {
    if (!this.activeUser()) return;

    this.assignRoleId.set(null);
    this.assignError.set(null);
    this.assignModalOpen.set(true);
  }

  closeAssignModal(): void {
    this.assignModalOpen.set(false);
    this.assignRoleId.set(null);
    this.assignError.set(null);
  }

  updateAssignRoleId(roleId: number | null): void {
    this.assignRoleId.set(roleId);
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

    this.assignError.set(null);

    this.store.assignRole(user.id, roleId, () => {
      this.assignModalOpen.set(false);
      this.closeUserModal();
      this.store.loadEmployees();
    });
  }

  openRemoveModal(): void {
    if (!this.activeUser()) return;

    this.removeError.set(null);
    this.removeModalOpen.set(true);
  }

  closeRemoveModal(): void {
    this.removeModalOpen.set(false);
    this.removeError.set(null);
  }

  submitRemoveRole(): void {
    const user = this.activeUser();

    if (!user) return;

    if (!user.roleLevel) {
      this.removeError.set('This user does not have an assigned role.');
      return;
    }

    this.removeError.set(null);

    this.store.removeRole(user.id, user.roleLevel, () => {
      this.removeModalOpen.set(false);
      this.closeUserModal();
      this.store.loadEmployees();
    });
  }

  onVerifyEmail(): void {
    const user = this.activeUser();

    if (!user) return;

    this.store.verifyEmail(user.id, () => {
      this.closeUserModal();
      this.store.loadEmployees();
    });
  }

  onVerifyPhone(): void {
    const user = this.activeUser();

    if (!user) return;

    this.store.verifyPhone(user.id, () => {
      this.closeUserModal();
      this.store.loadEmployees();
    });
  }

  openPasswordModal(): void {
    if (!this.activeUser()) return;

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

    this.passwordError.set(null);
    this.passwordSubmitting.set(true);

    this.store.changeUserPassword(user.id, currentPassword, newPassword, confirmNewPassword, () => {
      this.passwordSubmitting.set(false);
      this.closeUserModal();
      this.store.loadEmployees();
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

  openRegisterModal(): void {
    this.resetRegisterForm();
    this.registerModalOpen.set(true);
  }

  closeRegisterModal(): void {
    this.registerModalOpen.set(false);
    this.resetRegisterForm();
  }

  updateRegisterField(field: keyof RegisterEmployeeRequestDto, value: string): void {
    this.registerForm.update((form) => ({
      ...form,
      [field]: value,
    }));

    this.registerError.set(null);
  }

  updateRegisterRoleId(roleId: number): void {
    this.registerForm.update((form) => ({
      ...form,
      roleId,
    }));

    this.registerError.set(null);
  }

  submitRegisterEmployee(): void {
    const request = this.registerForm();

    if (
      !request.firstName.trim() ||
      !request.lastName.trim() ||
      !request.userName.trim() ||
      !request.email.trim() ||
      !request.password ||
      !request.confirmPassword ||
      !request.phoneNumber.trim()
    ) {
      this.registerError.set('All fields are required.');
      return;
    }

    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(request.email.trim())) {
      this.registerError.set('Please enter a valid email address.');
      return;
    }

    if (!this.roleOptions.some((role) => role.id === request.roleId)) {
      this.registerError.set('Please select a valid employee role.');
      return;
    }

    if (request.password !== request.confirmPassword) {
      this.registerError.set('Passwords do not match.');
      return;
    }

    if (request.password.length < 6) {
      this.registerError.set('Password must be at least 6 characters.');
      return;
    }

    this.registerError.set(null);

    const { confirmPassword, ...payload } = request;

    this.store.registerEmployee(payload, () => {
      this.closeRegisterModal();
      this.store.loadEmployees();
    });
  }

  private resetRegisterForm(): void {
    this.registerForm.set({
      firstName: '',
      lastName: '',
      userName: '',
      email: '',
      password: '',
      confirmPassword: '',
      phoneNumber: '',
      roleId: 0,
      avatar: '',
    });

    this.registerError.set(null);
  }
}
