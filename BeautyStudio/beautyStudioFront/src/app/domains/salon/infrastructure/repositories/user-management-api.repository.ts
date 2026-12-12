import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';

import { UserManagementRepository } from '../../application/ports/user-management-repository.port';
import {
  AssignRoleRequest,
  ManagedUser,
  RegisterEmployeeRequest,
  RemoveRoleRequest,
  ROLE_BY_ID,
  ROLE_IDS,
  RoleName,
  UserRole,
} from '../../domain/models/managed-user.model';
import { UserManagementApi } from '../api/user-management.api';
import { ManagedUserDto, ManagedUsersResponseDto } from '../api/dtos/managed-user.dto';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import {
  ChangePasswordRequest,
  RemoveRoleRequestV2,
  VerifyEmailRequest,
  VerifyPhoneRequest,
} from '../../domain/models/role-actions.model';
import { RegisterEmployeeRequestDto } from '../api/dtos/register-employee-request.dto';
import { PaginationRequest } from 'src/app/shared/pagination/pagination-request';
import { PagedResult } from 'src/app/shared/pagination/paged-result';
import {
  EmployeeDropdownDto,
  EmployeeDropdownRequest,
} from '../../domain/models/employee-dropdown.models';

@Injectable({ providedIn: 'root' })
export class UserManagementApiRepository extends UserManagementRepository {
  private readonly api = inject(UserManagementApi);

  override getUsers(
    request: PaginationRequest,
  ): Observable<ApiResultOf<PagedResult<ManagedUserDto>>> {
    return this.api.getUsers(request).pipe(
      map((response) => {
        if (!response.succeeded) {
          throw new Error(response.errors?.[0] ?? 'Failed to load users');
        }

        return response;
      }),
    );
  }

  override getEmployeesForDropdown(
    request: EmployeeDropdownRequest,
  ): Observable<ApiResultOf<PagedResult<EmployeeDropdownDto>>> {
    return this.api.getEmployeesForDropdown(request).pipe(
      map((response) => {
        if (!response.succeeded) {
          throw new Error(response.errors?.[0] ?? 'Failed to load employees for dropdown');
        }

        return response;
      }),
    );
  }

  override getEmployees(
    request: PaginationRequest,
  ): Observable<ApiResultOf<PagedResult<ManagedUserDto>>> {
    return this.api.getEmployees(request).pipe(
      map((response) => {
        if (!response.succeeded) {
          throw new Error(response.errors?.[0] ?? 'Failed to load employees');
        }

        return response;
      }),
    );
  }

  override getUserById(id: number): Observable<ManagedUser> {
    return this.api.getUserById(id).pipe(
      map((response) => {
        if (!response.data) {
          throw new Error('No user found');
        }

        return this.mapUser(response.data);
      }),
    );
  }

  override assignRole(req: AssignRoleRequest): Observable<void> {
    return this.api.assignRole(req).pipe(map(() => undefined));
  }

  // override removeRole(req: RemoveRoleRequest): Observable<void> {
  //   return this.api.removeRole(req).pipe(map(() => undefined));
  // }

  // override registerEmployee(req: RegisterEmployeeRequest): Observable<RegisterEmployeeRequestDto> {
  //   return this.api.registerEmployee(req).pipe(
  //     map((response) => {
  //       if (!response.data) {
  //         throw new Error('Empty register-employee response');
  //       }

  //       return this.mapUser(response.data);
  //     }),
  //   );
  // }
  override registerEmployee(req: RegisterEmployeeRequest): Observable<RegisterEmployeeRequestDto> {
    return this.api.registerEmployee(req).pipe(
      map((response) => {
        if (!response.data) {
          throw new Error('Empty register-employee response');
        }
        return {
          firstName: response.data.firstName,
          lastName: response.data.lastName,
          userName: response.data.userName,
          email: response.data.email,
          password: response.data.password,
          confirmPassword: response.data.password,
          phoneNumber: response.data.phoneNumber,
          roleId: response.data.roleId,
          avatar: '',
        };
      }),
    );
  }

  override removeRole(req: RemoveRoleRequest): Observable<void> {
    return this.api.removeRoleById(req.userId, req.roleId).pipe(
      map((res) => {
        if (!res.succeeded) throw new Error(res.errors?.[0] ?? 'Remove role failed');
        return undefined;
      }),
    );
  }

  // override removeRoleByName(req: RemoveRoleRequest): Observable<void> {
  //   const roleId = ROLE_IDS[req.role as keyof typeof ROLE_IDS];
  //   if (roleId === undefined) {
  //     throw new Error(`Unknown role: ${req.role}`);
  //   }
  //   return this.removeRole({ userId: req.userId, roleId });
  // }

  override verifyEmail(req: VerifyEmailRequest): Observable<void> {
    return this.api.verifyEmail(req.userId).pipe(
      map((res) => {
        if (!res.succeeded) throw new Error(res.errors?.[0] ?? 'Verify email failed');
        return undefined;
      }),
    );
  }

  override verifyPhone(req: VerifyPhoneRequest): Observable<void> {
    return this.api.verifyPhone(req.userId).pipe(
      map((res) => {
        if (!res.succeeded) throw new Error(res.errors?.[0] ?? 'Verify phone failed');
        return undefined;
      }),
    );
  }

  override changePassword(req: ChangePasswordRequest): Observable<void> {
    return this.api.changeUserPassword(req.currentPassword, req.newPassword).pipe(
      map((res) => {
        if (!res.succeeded) throw new Error(res.errors?.[0] ?? 'Change password failed');
        return undefined;
      }),
    );
  }

  private mapUser(dto: ManagedUserDto): ManagedUser {
    const roleName = dto.roleName ?? ROLE_BY_ID[dto.roleLevel];

    const roles: UserRole[] = roleName ? [roleName as UserRole] : [];

    return {
      id: dto.id,
      userId: dto.id,

      firstName: dto.firstName,
      lastName: dto.lastName,
      fullName: `${dto.firstName} ${dto.lastName}`.trim(),

      roleId: dto.roleLevel,
      roles,

      // Тези полета не присъстват в Identity DTO.
      locationId: 0,
      bio: null,
      profilePhotoUrl: null,
      experienceYears: 0,
      employmentStatus: 1,
      canReceiveAppointments: false,
      isVisibleInBooking: false,
      points: 0,

      email: dto.email,
      isActive: dto.isActive,
      createdAt: dto.createdAt,
    };
  }
}
