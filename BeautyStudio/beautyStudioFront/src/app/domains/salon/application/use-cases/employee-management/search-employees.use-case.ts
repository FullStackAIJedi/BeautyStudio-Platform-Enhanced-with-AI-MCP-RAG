import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { EmployeeManagementRepository } from '../../ports/employee-management-repository.port';
import {
  EmployeeSearchResult,
  SearchEmployeesRequest,
} from '../../../domain/models/employee-management.model';

@Injectable({ providedIn: 'root' })
export class SearchEmployeesUseCase {
  private readonly repo = inject(EmployeeManagementRepository);
  execute(
    request: SearchEmployeesRequest,
    isPublic = false,
  ): Observable<ApiResultOf<EmployeeSearchResult>> {
    return this.repo.searchEmployees(request, isPublic);
  }
}
