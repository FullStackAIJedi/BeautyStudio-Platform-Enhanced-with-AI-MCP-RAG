import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { SkillManagementRepository } from '../../ports/skill-мanagement-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { EmployeeSkillDto } from '../../../infrastructure/api/dtos/skill-management.dto';

@Injectable({ providedIn: 'root' })
export class GetEmployeeSkillsByIdUseCase {
  private repo = inject(SkillManagementRepository);

  execute(employeeId: number, page: number, pageSize: number, search?: string) {
    return this.repo.getEmployeeSkillsById(employeeId, page, pageSize, search);
  }
}
