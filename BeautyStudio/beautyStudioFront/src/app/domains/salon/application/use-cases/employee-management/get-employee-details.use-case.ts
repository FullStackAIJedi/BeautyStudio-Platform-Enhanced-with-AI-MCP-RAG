import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { EmployeeManagementRepository } from '../../ports/employee-management-repository.port';
import { EmployeeDetails } from '../../../domain/models/employee-management.model';

@Injectable({ providedIn: 'root' })
export class GetEmployeeDetailsUseCase {
  private readonly repo = inject(EmployeeManagementRepository);
  execute(id: number): Observable<ApiResultOf<EmployeeDetails>> {
    return this.repo.getEmployeeDetails(id);
  }
}
