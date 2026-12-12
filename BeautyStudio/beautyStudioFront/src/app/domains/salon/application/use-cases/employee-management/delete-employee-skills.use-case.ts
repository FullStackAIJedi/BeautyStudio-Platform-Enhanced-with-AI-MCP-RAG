import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { EmployeeManagementRepository } from '../../ports/employee-management-repository.port';
import { DeleteEmployeeSkillsRequest } from '../../../domain/models/employee-management.model';

@Injectable({ providedIn: 'root' })
export class DeleteEmployeeSkillsUseCase {
  private readonly repo = inject(EmployeeManagementRepository);
  execute(request: DeleteEmployeeSkillsRequest): Observable<void> {
    return this.repo.deleteEmployeeSkills(request);
  }
}
