import { Observable } from 'rxjs';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { PagedResult } from 'src/app/shared/pagination/paged-result';
import {
  SkillPaginationRequest,
  CreateSkillRequest,
  EditSkillRequest,
  DeleteSkillRequest,
} from '../../domain/models/skill.model';
import {
  PaginatedEmployeeSkillsDto,
  SkillDto,
} from '../../infrastructure/api/dtos/skill-management.dto';

export abstract class SkillManagementRepository {
  abstract getSkills(
    request: SkillPaginationRequest,
  ): Observable<ApiResultOf<PagedResult<SkillDto>>>;
  abstract getEmployeeSkillsById(
    employeeId: number,
    page: number,
    pageSize: number,
    search?: string,
  ): Observable<ApiResultOf<PaginatedEmployeeSkillsDto>>;
  abstract createSkill(request: CreateSkillRequest): Observable<ApiResultOf<number>>;
  abstract editSkill(request: EditSkillRequest): Observable<ApiResultOf<number>>;
  abstract deleteSkill(request: DeleteSkillRequest): Observable<ApiResultOf<void>>;
}
