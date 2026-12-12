import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UserManagementRepository } from '../ports/user-management-repository.port';
import {
  EmployeeDropdownDto,
  EmployeeDropdownRequest,
} from '../../domain/models/employee-dropdown.models';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { PagedResult } from 'src/app/shared/pagination/paged-result';

@Injectable({ providedIn: 'root' })
export class GetEmployeeDropdownUseCase {
  private readonly repo = inject(UserManagementRepository);

  execute(
    request: EmployeeDropdownRequest,
  ): Observable<ApiResultOf<PagedResult<EmployeeDropdownDto>>> {
    return this.repo.getEmployeesForDropdown(request);
  }
}
