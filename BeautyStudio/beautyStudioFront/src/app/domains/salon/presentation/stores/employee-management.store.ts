import { Injectable, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import {
  AddEmployeeCertificationsRequest,
  AddEmployeeSkillsRequest,
  AssignEmployeeToServiceRequest,
  AssignServiceEmployeesRequest,
  DeleteEmployeeCertificationsRequest,
  DeleteEmployeeSkillsRequest,
  EmployeeDetails,
  EmployeeSearchResult,
  EmployeeServices,
  SearchEmployeesRequest,
  ServiceEmployees,
  UpdateEmployeeProfileRequest,
} from '../../domain/models/employee-management.model';

import { SearchEmployeesUseCase } from '../../application/use-cases/employee-management/search-employees.use-case';
import { GetEmployeeDetailsUseCase } from '../../application/use-cases/employee-management/get-employee-details.use-case';
import { UpdateEmployeeProfileUseCase } from '../../application/use-cases/employee-management/update-employee-profile.use-case';
import { GetEmployeeServicesUseCase } from '../../application/use-cases/employee-management/get-employee-services.use-case';
import { GetServiceEmployeesUseCase } from '../../application/use-cases/employee-management/get-service-employees.use-case';
import { AssignServiceEmployeesUseCase } from '../../application/use-cases/employee-management/assign-service-employees.use-case';
import { AssignEmployeeToServiceUseCase } from '../../application/use-cases/employee-management/assign-employee-to-service.use-case';
import { RemoveEmployeeFromServiceUseCase } from '../../application/use-cases/employee-management/remove-employee-from-service.use-case';
import { AddEmployeeSkillsUseCase } from '../../application/use-cases/employee-management/add-employee-skills.use-case';
import { DeleteEmployeeSkillsUseCase } from '../../application/use-cases/employee-management/delete-employee-skills.use-case';
import { AddEmployeeCertificationsUseCase } from '../../application/use-cases/employee-management/add-employee-certifications.use-case';
import { DeleteEmployeeCertificationsUseCase } from '../../application/use-cases/employee-management/delete-employee-certifications.use-case';
import { STORAGE_PORT } from 'src/app/core/local-storage/storage.port';

@Injectable({ providedIn: 'root' })
export class EmployeeManagementStore {
  private searchEmployeesUseCase = inject(SearchEmployeesUseCase);
  private getEmployeeDetailsUseCase = inject(GetEmployeeDetailsUseCase);
  private updateEmployeeProfileUseCase = inject(UpdateEmployeeProfileUseCase);
  private getEmployeeServicesUseCase = inject(GetEmployeeServicesUseCase);
  private getServiceEmployeesUseCase = inject(GetServiceEmployeesUseCase);
  private assignServiceEmployeesUseCase = inject(AssignServiceEmployeesUseCase);
  private assignEmployeeToServiceUseCase = inject(AssignEmployeeToServiceUseCase);
  private removeEmployeeFromServiceUseCase = inject(RemoveEmployeeFromServiceUseCase);
  private addEmployeeSkillsUseCase = inject(AddEmployeeSkillsUseCase);
  private deleteEmployeeSkillsUseCase = inject(DeleteEmployeeSkillsUseCase);
  private addEmployeeCertificationsUseCase = inject(AddEmployeeCertificationsUseCase);
  private deleteEmployeeCertificationsUseCase = inject(DeleteEmployeeCertificationsUseCase);

  private readonly storage = inject(STORAGE_PORT);
  readonly currentEmployeeId = signal<number | null>(
    this.storage.get<number>('employee.currentId'),
  );

  employees = signal<EmployeeSearchResult | null>(null);
  selectedEmployee = signal<EmployeeDetails | null>(null);
  employeeServices = signal<EmployeeServices | null>(null);
  serviceEmployees = signal<ServiceEmployees | null>(null);

  isLoading = signal(false);
  error = signal<string | null>(null);

  searchEmployees(request: SearchEmployeesRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.searchEmployeesUseCase
      .execute(request, false)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          this.employees.set(response.data ?? null);
          onSuccess?.();
        },
        error: () => this.error.set('Failed to search employees'),
      });
  }

  searchPublicEmployees(request: SearchEmployeesRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.searchEmployeesUseCase
      .execute(request, true)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          this.employees.set(response.data ?? null);
          onSuccess?.();
        },
        error: () => this.error.set('Failed to search public employees'),
      });
  }

  loadEmployeeDetails(id: number, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.getEmployeeDetailsUseCase
      .execute(id)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          const employee = response.data ?? null;
          console.log('employee', employee);
          this.selectedEmployee.set(employee);

          if (employee?.id != null) {
            const employeeId = Number(employee.id);

            this.currentEmployeeId.set(employeeId);

            this.storage.set<number>('employee.currentId', employeeId);
          } else {
            this.currentEmployeeId.set(null);
            this.storage.remove('employee.currentId');
          }

          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to load employee details');
        },
      });
  }

  clearCurrentEmployee(): void {
    this.currentEmployeeId.set(null);
    this.selectedEmployee.set(null);
    this.storage.remove('employee.currentId');
  }

  updateEmployeeProfile(request: UpdateEmployeeProfileRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.updateEmployeeProfileUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: () => {
          this.error.set(null);

          this.selectedEmployee.update((employee) => {
            if (!employee) return null;

            return {
              ...employee,

              ...(request.firstName !== null && request.firstName !== undefined
                ? { firstName: request.firstName }
                : {}),

              ...(request.lastName !== null && request.lastName !== undefined
                ? { lastName: request.lastName }
                : {}),

              ...(request.bio !== null && request.bio !== undefined ? { bio: request.bio } : {}),

              ...(request.email !== null && request.email !== undefined
                ? { email: request.email }
                : {}),

              ...(request.userName !== null && request.userName !== undefined
                ? { userName: request.userName }
                : {}),

              ...(request.phoneNumber !== null && request.phoneNumber !== undefined
                ? { phoneNumber: request.phoneNumber }
                : {}),

              ...(request.profilePhotoUrl !== null && request.profilePhotoUrl !== undefined
                ? { profilePhotoUrl: request.profilePhotoUrl }
                : {}),

              ...(request.experienceYears !== null && request.experienceYears !== undefined
                ? { experienceYears: request.experienceYears }
                : {}),

              ...(request.employmentStatus !== null && request.employmentStatus !== undefined
                ? { employmentStatus: request.employmentStatus }
                : {}),

              ...(request.canReceiveAppointments !== null &&
              request.canReceiveAppointments !== undefined
                ? { canReceiveAppointments: request.canReceiveAppointments }
                : {}),

              ...(request.isVisibleInBooking !== null && request.isVisibleInBooking !== undefined
                ? { isVisibleInBooking: request.isVisibleInBooking }
                : {}),
            };
          });

          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to update employee profile');
        },
      });
  }

  loadEmployeeServices(employeeId: number, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.getEmployeeServicesUseCase
      .execute(employeeId)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          this.employeeServices.set(response.data ?? null);
          console.log('Loaded employee Services:', response.data);

          onSuccess?.();
        },
        error: () => this.error.set('Failed to load employee services'),
      });
  }

  loadServiceEmployees(serviceId: number, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.getServiceEmployeesUseCase
      .execute(serviceId)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          this.serviceEmployees.set(response.data ?? null);
          onSuccess?.();
        },
        error: () => this.error.set('Failed to load service employees'),
      });
  }

  assignServiceEmployees(request: AssignServiceEmployeesRequest, onSuccess?: () => void): void {
    this.error.set(null);
    this.isLoading.set(true);

    this.assignServiceEmployeesUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors?.join(', ') || 'Failed to assign employees to service.');
            return;
          }

          this.error.set(null);
          onSuccess?.();
        },
        error: (error) => {
          const backendErrors = error?.error?.errors;

          this.error.set(
            Array.isArray(backendErrors) && backendErrors.length > 0
              ? backendErrors.join(', ')
              : error?.message || 'Failed to assign employees to service.',
          );
        },
      });
  }

  assignEmployeeToService(request: AssignEmployeeToServiceRequest, onSuccess?: () => void): void {
    this.assignEmployeeToServiceUseCase.execute(request).subscribe({
      next: () => {
        this.error.set(null);
        onSuccess?.();
      },
      error: () => this.error.set('Failed to assign employee to service'),
    });
  }

  removeEmployeeFromService(serviceId: number, employeeId: number, onSuccess?: () => void): void {
    this.removeEmployeeFromServiceUseCase.execute(serviceId, employeeId).subscribe({
      next: () => {
        this.error.set(null);
        onSuccess?.();
      },
      error: () => this.error.set('Failed to remove employee from service'),
    });
  }

  addEmployeeSkills(request: AddEmployeeSkillsRequest, onSuccess?: () => void): void {
    this.addEmployeeSkillsUseCase.execute(request).subscribe({
      next: () => {
        this.error.set(null);
        onSuccess?.();
      },
      error: () => this.error.set('Failed to add employee skills'),
    });
  }

  deleteEmployeeSkills(request: DeleteEmployeeSkillsRequest, onSuccess?: () => void): void {
    this.deleteEmployeeSkillsUseCase.execute(request).subscribe({
      next: () => {
        this.error.set(null);
        onSuccess?.();
      },
      error: () => this.error.set('Failed to delete employee skills'),
    });
  }

  addEmployeeCertifications(
    request: AddEmployeeCertificationsRequest,
    onSuccess?: () => void,
  ): void {
    this.addEmployeeCertificationsUseCase.execute(request).subscribe({
      next: () => {
        this.error.set(null);
        onSuccess?.();
      },
      error: () => this.error.set('Failed to add employee certifications'),
    });
  }

  deleteEmployeeCertifications(
    request: DeleteEmployeeCertificationsRequest,
    onSuccess?: () => void,
  ): void {
    this.deleteEmployeeCertificationsUseCase.execute(request).subscribe({
      next: () => {
        this.error.set(null);
        onSuccess?.();
      },
      error: () => this.error.set('Failed to delete employee certifications'),
    });
  }
}
