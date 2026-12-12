import { Observable } from 'rxjs';
import {
  AssignRoleRequest,
  ManagedUser,
  RegisterEmployeeRequest,
  RemoveRoleRequest,
} from '../../domain/models/managed-user.model';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { ManagedUserDto } from '../../infrastructure/api/dtos/managed-user.dto';
import {
  ChangePasswordRequest,
  VerifyEmailRequest,
  VerifyPhoneRequest,
} from '../../domain/models/role-actions.model';
import { RegisterEmployeeRequestDto } from '../../infrastructure/api/dtos/register-employee-request.dto';
import { PagedResult } from 'src/app/shared/pagination/paged-result';
import { PaginationRequest } from 'src/app/shared/pagination/pagination-request';
import {
  EmployeeDropdownDto,
  EmployeeDropdownRequest,
} from '../../domain/models/employee-dropdown.models';

export abstract class UserManagementRepository {
  abstract getUsers(
    request: PaginationRequest,
  ): Observable<ApiResultOf<PagedResult<ManagedUserDto>>>;

  abstract getEmployees(
    request: PaginationRequest,
  ): Observable<ApiResultOf<PagedResult<ManagedUserDto>>>;

  abstract getEmployeesForDropdown(
    request: EmployeeDropdownRequest,
  ): Observable<ApiResultOf<PagedResult<EmployeeDropdownDto>>>;

  abstract getUserById(id: number): Observable<ManagedUser>;
  abstract assignRole(req: AssignRoleRequest): Observable<void>;
  abstract removeRole(req: RemoveRoleRequest): Observable<void>;
  abstract registerEmployee(req: RegisterEmployeeRequest): Observable<RegisterEmployeeRequestDto>;

  abstract verifyEmail(req: VerifyEmailRequest): Observable<void>;
  abstract verifyPhone(req: VerifyPhoneRequest): Observable<void>;
  abstract changePassword(req: ChangePasswordRequest): Observable<void>;
}
