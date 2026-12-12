import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { UserManagementRepository } from '../ports/user-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { ManagedUserDto } from '../../infrastructure/api/dtos/managed-user.dto';
import { PaginationRequest } from 'src/app/shared/pagination/pagination-request';
import { PagedResult } from 'src/app/shared/pagination/paged-result';

@Injectable({ providedIn: 'root' })
export class GetEmployeesUseCase {
  private repo = inject(UserManagementRepository);
  execute(request: PaginationRequest): Observable<ApiResultOf<PagedResult<ManagedUserDto>>> {
    return this.repo.getEmployees(request);
  }
}
