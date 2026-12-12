import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SkillManagementRepository } from '../../application/ports/skill-мanagement-repository.port';
import { SkillManagementApi } from '../api/skill-management.api';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { PagedResult } from 'src/app/shared/pagination/paged-result';
import {
  SkillPaginationRequest,
  CreateSkillRequest,
  EditSkillRequest,
  DeleteSkillRequest,
} from '../../domain/models/skill.model';
import {
  EmployeeSkillDto,
  PaginatedEmployeeSkillsDto,
  SkillDto,
} from '../api/dtos/skill-management.dto';

@Injectable({ providedIn: 'root' })
export class SkillManagementApiRepository extends SkillManagementRepository {
  private api = inject(SkillManagementApi);

  getSkills(request: SkillPaginationRequest): Observable<ApiResultOf<PagedResult<SkillDto>>> {
    return this.api.getSkills(request);
  }

  getEmployeeSkillsById(
    employeeId: number,
    page: number,
    pageSize: number,
    search?: string,
  ): Observable<ApiResultOf<PaginatedEmployeeSkillsDto>> {
    return this.api.getEmployeeSkillsById(employeeId, page, pageSize, search);
  }

  createSkill(request: CreateSkillRequest): Observable<ApiResultOf<number>> {
    return this.api.createSkill(request);
  }

  editSkill(request: EditSkillRequest): Observable<ApiResultOf<number>> {
    return this.api.editSkill(request);
  }

  deleteSkill(request: DeleteSkillRequest): Observable<ApiResultOf<void>> {
    return this.api.deleteSkill(request);
  }
}
