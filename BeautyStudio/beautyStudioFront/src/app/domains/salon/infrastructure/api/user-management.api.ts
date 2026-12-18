import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import {
  AssignRoleRequest,
  RegisterEmployeeRequest,
  RemoveRoleRequest,
} from '../../domain/models/managed-user.model';
import { ManagedUserDto } from './dtos/managed-user.dto';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';

import { LocalStorageAdapter } from 'src/app/core/local-storage/local-storage.adapter';
import { RegisterEmployeeRequestDto } from './dtos/register-employee-request.dto';
import { PaginationRequest } from 'src/app/shared/pagination/pagination-request';
import { PagedResult } from 'src/app/shared/pagination/paged-result';
import {
  EmployeeDropdownDto,
  EmployeeDropdownRequest,
} from '../../domain/models/employee-dropdown.models';

@Injectable({ providedIn: 'root' })
export class UserManagementApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5000/api/identity';
  private readonly baseUrlDropdown = 'http://localhost:5000/api/salon';
  private readonly localStorage = inject(LocalStorageAdapter);

  private getUserRoleId(): number {
    const session = this.localStorage.get<any>('identity.session');
    return session?.roleLevel ?? 0;
  }

  getUsers(request: PaginationRequest): Observable<ApiResultOf<PagedResult<ManagedUserDto>>> {
    request.roleLevel = 1;
    console.log('getUsers - request', request);
    let params = new HttpParams().set('page', request.page).set('pageSize', request.pageSize);

    if (request.search?.trim()) {
      params = params.set('search', request.search.trim());
    }

    if (request.roleLevel !== undefined) {
      params = params.set('roleLevel', request.roleLevel);
    }

    return this.http.get<ApiResultOf<PagedResult<ManagedUserDto>>>(`${this.baseUrl}/all`, {
      params,
      withCredentials: true,
    });
  }

  getEmployeesForDropdown(
    request: EmployeeDropdownRequest,
  ): Observable<ApiResultOf<PagedResult<EmployeeDropdownDto>>> {
    let params = new HttpParams().set('page', request.page).set('pageSize', request.pageSize);

    if (request.firstName?.trim()) {
      params = params.set('firstName', request.firstName.trim());
    }

    if (request.lastName?.trim()) {
      params = params.set('lastName', request.lastName.trim());
    }

    return this.http.get<ApiResultOf<PagedResult<EmployeeDropdownDto>>>(
      `${this.baseUrlDropdown}/employees/dropdown`,
      {
        params,
        withCredentials: true,
      },
    );
  }

  //it si correct to get identity all from here, thats ok do not change! Identity properties are employee properies
  getEmployees(request: PaginationRequest): Observable<ApiResultOf<PagedResult<ManagedUserDto>>> {
    let params = new HttpParams().set('page', request.page).set('pageSize', request.pageSize);

    if (request.search?.trim()) {
      params = params.set('search', request.search.trim());
    }

    if (request.roleLevel !== undefined) {
      params = params.set('roleLevel', request.roleLevel);
    }

    return this.http.get<ApiResultOf<PagedResult<ManagedUserDto>>>(`${this.baseUrl}/all`, {
      params,
      withCredentials: true,
    });
  }

  getUserById(id: number): Observable<{ data: ManagedUserDto }> {
    return this.http.get<{ data: ManagedUserDto }>(`${this.baseUrl}/users/${id}`, {
      withCredentials: true,
    });
  }

  assignRole(request: AssignRoleRequest): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/assign-role`, request, {
      withCredentials: true,
    });
  }

  removeRole(request: RemoveRoleRequest): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/remove-role`, request, {
      withCredentials: true,
    });
  }

  registerEmployee(
    request: RegisterEmployeeRequest,
  ): Observable<{ data: RegisterEmployeeRequestDto }> {
    return this.http.post<{ data: RegisterEmployeeRequestDto }>(
      `${this.baseUrl}/register-employee`,
      request,
      {
        withCredentials: true,
      },
    );
  }

  verifyEmail(userId: number): Observable<ApiResultOf<void>> {
    return this.http.put<ApiResultOf<void>>(
      `${this.baseUrl}/verify-email/${userId}`,
      {},
      { withCredentials: true },
    );
  }

  verifyPhone(userId: number): Observable<ApiResultOf<void>> {
    return this.http.put<ApiResultOf<void>>(
      `${this.baseUrl}/verify-phone/${userId}`,
      {},
      { withCredentials: true },
    );
  }

  changeUserPassword(currentPassword: string, newPassword: string): Observable<ApiResultOf<void>> {
    return this.http.post<ApiResultOf<void>>(
      `${this.baseUrl}/change-password`,
      { currentPassword, newPassword },
      { withCredentials: true },
    );
  }

  removeRoleById(userId: number, roleId: number): Observable<ApiResultOf<void>> {
    return this.http.delete<ApiResultOf<void>>(`${this.baseUrl}/remove-role`, {
      body: { userId, roleId },
      withCredentials: true,
    });
  }
}
