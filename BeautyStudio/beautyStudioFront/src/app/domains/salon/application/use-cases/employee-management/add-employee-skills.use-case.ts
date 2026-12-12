import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { EmployeeManagementRepository } from '../../ports/employee-management-repository.port';
import { AddEmployeeSkillsRequest } from '../../../domain/models/employee-management.model';

@Injectable({ providedIn: 'root' })
export class AddEmployeeSkillsUseCase {
  private readonly repo = inject(EmployeeManagementRepository);
  execute(request: AddEmployeeSkillsRequest): Observable<void> {
    return this.repo.addEmployeeSkills(request);
  }
}
