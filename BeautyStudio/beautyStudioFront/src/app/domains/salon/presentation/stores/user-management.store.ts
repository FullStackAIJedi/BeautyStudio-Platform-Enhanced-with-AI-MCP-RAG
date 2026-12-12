import { Injectable, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { GetUsersUseCase } from '../../application/use-cases/get-users.use-case';
import { GetUserByIdUseCase } from '../../application/use-cases/get-user-by-id.use-case';
import { AssignRoleUseCase } from '../../application/use-cases/assign-role.use-case';
import { RemoveRoleUseCase } from '../../application/use-cases/remove-role.use-case';
import { RegisterEmployeeUseCase } from '../../application/use-cases/register-employee.use-case';
import {
  ManagedUser,
  RegisterEmployeeRequest,
  ROLE_IDS,
  RoleName,
  UserRole,
} from '../../domain/models/managed-user.model';
import { ManagedUserDto } from '../../infrastructure/api/dtos/managed-user.dto';
import { GetEmployeesUseCase } from '../../application/use-cases/get-employees.use-case';
import { ChangePasswordUseCase } from 'src/app/domains/identity/application/use-cases/change-password.use-case';
import { VerifyEmailUseCase } from '../../application/use-cases/verify-email.use-case';
import { VerifyPhoneUseCase } from '../../application/use-cases/verify-phone.use-case';
import { PaginationRequest } from 'src/app/shared/pagination/pagination-request';
import { GetEmployeeDropdownUseCase } from '../../application/use-cases/get-employee-dropdown.use-case';
import {
  EmployeeDropdownDto,
  EmployeeDropdownRequest,
} from '../../domain/models/employee-dropdown.models';

@Injectable({ providedIn: 'root' })
export class UserManagementStore {
  private getUsersUseCase = inject(GetUsersUseCase);

  private changePasswordUseCase = inject(ChangePasswordUseCase);
  private verifyEmailUseCase = inject(VerifyEmailUseCase);
  private verifyPhoneUseCase = inject(VerifyPhoneUseCase);
  private assignRoleUseCase = inject(AssignRoleUseCase);
  private removeRoleUseCase = inject(RemoveRoleUseCase);
  private getEmployeesUseCase = inject(GetEmployeesUseCase);
  private getUserByIdUseCase = inject(GetUserByIdUseCase);
  private registerEmployeeUseCase = inject(RegisterEmployeeUseCase);

  private readonly getEmployeeDropdownUseCase = inject(GetEmployeeDropdownUseCase);
  readonly employeeDropdownItems = signal<EmployeeDropdownDto[]>([]);
  readonly employeeDropdownPage = signal(1);
  readonly employeeDropdownPageSize = signal(10);
  readonly employeeDropdownTotalCount = signal(0);
  readonly employeeDropdownTotalPages = signal(0);
  readonly employeeDropdownHasNextPage = signal(false);
  readonly employeeDropdownFirstName = signal('');
  readonly employeeDropdownLastName = signal('');
  readonly employeeDropdownLoading = signal(false);
  readonly employeeDropdownError = signal<string | null>(null);

  selectedUser = signal<ManagedUser | null>(null);
  availableRoles: UserRole[] = ['Boss', 'Salon Director', 'Salon Manager', 'Stylist', 'Client'];

  readonly employees = signal<ManagedUserDto[]>([]);
  readonly currentPage = signal(1);
  readonly pageSize = signal(10);
  readonly totalCount = signal(0);
  readonly totalPages = signal(0);
  readonly hasNextPage = signal(false);
  readonly search = signal('');
  readonly roleLevel = signal<number | undefined>(undefined);
  readonly isLoading = signal(false);
  readonly error = signal<string | null>(null);

  readonly users = signal<ManagedUserDto[]>([]);
  readonly usersCurrentPage = signal(1);
  readonly usersPageSize = signal(10);
  readonly usersTotalCount = signal(0);
  readonly usersTotalPages = signal(0);
  readonly usersHasNextPage = signal(false);
  readonly usersSearch = signal('');
  readonly usersRoleLevel = signal<number | undefined>(undefined);

  private fetchEmployeeDropdown(reset: boolean): void {
    if (this.employeeDropdownLoading()) return;

    this.employeeDropdownLoading.set(true);
    this.employeeDropdownError.set(null);

    const request: EmployeeDropdownRequest = {
      page: this.employeeDropdownPage(),
      pageSize: this.employeeDropdownPageSize(),
      firstName: this.employeeDropdownFirstName(),
      lastName: this.employeeDropdownLastName(),
    };

    this.getEmployeeDropdownUseCase
      .execute(request)
      .pipe(finalize(() => this.employeeDropdownLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.employeeDropdownError.set(response.errors.join(', '));
            return;
          }

          const result = response.data;
          console.log('getEmployeeDropdownUseCase', result.data);
          this.employeeDropdownItems.update((current) =>
            reset ? result.data : [...current, ...result.data],
          );

          this.employeeDropdownPage.set(result.page + 1);
          this.employeeDropdownPageSize.set(result.pageSize);
          this.employeeDropdownTotalCount.set(result.totalCount);
          this.employeeDropdownTotalPages.set(result.totalPages);
          this.employeeDropdownHasNextPage.set(result.hasNextPage);
        },

        error: (error) => {
          this.employeeDropdownError.set(error.message ?? 'Failed to load employees');
        },
      });
  }

  loadEmployeeDropdown(firstName = '', lastName = ''): void {
    if (this.employeeDropdownLoading()) return;

    this.employeeDropdownFirstName.set(firstName);
    this.employeeDropdownLastName.set(lastName);

    this.employeeDropdownPage.set(1);
    this.employeeDropdownItems.set([]);
    this.employeeDropdownHasNextPage.set(false);

    this.fetchEmployeeDropdown(true);
  }
  loadMoreEmployeeDropdown(): void {
    if (this.employeeDropdownLoading()) return;

    if (!this.employeeDropdownHasNextPage()) return;

    this.fetchEmployeeDropdown(false);
  }

  loadEmployees(): void {
    this.isLoading.set(true);
    this.error.set(null);

    const request: PaginationRequest = {
      page: this.currentPage(),
      pageSize: this.pageSize(),
      search: this.search(),
      roleLevel: this.roleLevel(),
    };

    this.getEmployeesUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            this.employees.set([]);
            return;
          }

          const result = response.data;
          console.log('Pagination:', {
            page: result.page,
            pageSize: result.pageSize,
            totalCount: result.totalCount,
            totalPages: result.totalPages,
            hasNextPage: result.hasNextPage,
          });

          this.employees.set(result.data);

          this.currentPage.set(result.page);
          this.pageSize.set(result.pageSize);
          this.totalCount.set(result.totalCount);
          this.totalPages.set(result.totalPages);
          this.hasNextPage.set(result.hasNextPage);
        },
        error: () => {
          this.error.set('Failed to load employees');
          this.employees.set([]);
        },
      });
  }

  changePage(page: number): void {
    if (page < 1 || page > this.totalPages() || page === this.currentPage()) {
      return;
    }

    this.currentPage.set(page);
    this.loadEmployees();
  }

  setSearch(value: string): void {
    this.search.set(value);
    this.currentPage.set(1);
    this.loadEmployees();
  }

  setRoleLevel(roleLevel: number | undefined): void {
    this.roleLevel.set(roleLevel);
    this.currentPage.set(1);
    this.loadEmployees();
  }

  loadUsers(): void {
    this.isLoading.set(true);
    this.error.set(null);

    const request: PaginationRequest = {
      page: this.usersCurrentPage(),
      pageSize: this.usersPageSize(),
      search: this.usersSearch(),
      roleLevel: this.usersRoleLevel(),
    };

    this.getUsersUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            this.users.set([]);
            return;
          }
          console.log('response', response.data);
          const result = response.data;

          this.users.set(result.data);
          this.usersCurrentPage.set(result.page);
          this.usersPageSize.set(result.pageSize);
          this.usersTotalCount.set(result.totalCount);
          this.usersTotalPages.set(result.totalPages);
          this.usersHasNextPage.set(result.hasNextPage);
        },
        error: () => {
          this.error.set('Failed to load users');
          this.users.set([]);
        },
      });
  }

  loadUserById(id: number): void {
    this.isLoading.set(true);
    this.getUserByIdUseCase
      .execute(id)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (user) => this.selectedUser.set(user),
        error: () => this.error.set('User not found'),
      });
  }

  assignRole(userId: number, roleId: number, onSuccess?: () => void): void {
    this.assignRoleUseCase.execute({ userId, roleId }).subscribe({
      next: () => {
        this.error.set(null);
        this.loadUsers();
        onSuccess?.();
      },
      error: () => this.error.set('Error assigning role'),
    });
  }

  removeRole(userId: number, roleId: number, onSuccess?: () => void): void {
    this.removeRoleUseCase.execute({ userId, roleId }).subscribe({
      next: () => {
        this.error.set(null);
        this.loadUsers();
        onSuccess?.();
      },
      error: () => this.error.set('Error removing role'),
    });
  }

  verifyEmail(userId: number, onSuccess?: () => void): void {
    this.verifyEmailUseCase.execute({ userId }).subscribe({
      next: () => {
        this.error.set(null);
        this.loadUsers();
        onSuccess?.();
      },
      error: () => this.error.set('Error verifying email'),
    });
  }

  verifyPhone(userId: number, onSuccess?: () => void): void {
    this.verifyPhoneUseCase.execute({ userId }).subscribe({
      next: () => {
        this.error.set(null);
        this.loadUsers();
        onSuccess?.();
      },
      error: () => this.error.set('Error verifying phone'),
    });
  }

  changeUserPassword(
    userId: number,
    currentPassword: string,
    newPassword: string,
    confirmNewPassword: string,
    onSuccess?: () => void,
  ): void {
    this.changePasswordUseCase
      .execute({
        currentPassword,
        newPassword,
        confirmNewPassword,
      })
      .subscribe({
        next: () => {
          this.error.set(null);
          onSuccess?.();
        },
        error: () => this.error.set('Password change failed'),
      });
  }

  registerEmployee(req: RegisterEmployeeRequest, onSuccess: () => void): void {
    this.isLoading.set(true);
    this.registerEmployeeUseCase
      .execute(req)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: () => onSuccess(),
        error: () => this.error.set('Registration failed'),
      });
  }
}
