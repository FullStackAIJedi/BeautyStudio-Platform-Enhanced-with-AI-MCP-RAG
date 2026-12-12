import { Injectable, inject } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { BaseHttpService } from 'src/app/core/http/base-http.service';
import { API_CONFIG } from 'src/app/core/http/api.config';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { PagedResult } from 'src/app/shared/pagination/paged-result';
import {
  SkillDto,
  CreateSkillRequestDto,
  EditSkillRequestDto,
  EmployeeSkillDto,
  PaginatedEmployeeSkillsDto,
} from './dtos/skill-management.dto';
import {
  SkillPaginationRequest,
  CreateSkillRequest,
  EditSkillRequest,
  DeleteSkillRequest,
} from '../../domain/models/skill.model';

@Injectable({ providedIn: 'root' })
export class SkillManagementApi {
  private readonly http = inject(BaseHttpService);
  private readonly baseUrl = `${API_CONFIG.salon}/employees`;

  getSkills(request: SkillPaginationRequest): Observable<ApiResultOf<PagedResult<SkillDto>>> {
    const params = new HttpParams()
      .set('page', request.page.toString())
      .set('pageSize', request.pageSize.toString())
      .set('search', request.search ?? '');

    return this.http.get<PagedResult<SkillDto>>(`${this.baseUrl}/skills`, params);
  }

  getEmployeeSkillsById(
    employeeId: number,
    page: number,
    pageSize: number,
    search?: string,
  ): Observable<ApiResultOf<PaginatedEmployeeSkillsDto>> {
    const params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString())
      .set('search', search ?? '');

    return this.http.get<PaginatedEmployeeSkillsDto>(
      `${this.baseUrl}/${employeeId}/skills`,
      params,
    );
  }

  createSkill(request: CreateSkillRequest): Observable<ApiResultOf<number>> {
    const dto: CreateSkillRequestDto = {
      employeeId: request.employeeId,
      skillName: request.skillName,
      skillLevel: request.skillLevel,
    };
    return this.http.post<number, CreateSkillRequestDto>(
      `${this.baseUrl}/${request.employeeId}/skills`,
      dto,
    );
  }

  editSkill(request: EditSkillRequest): Observable<ApiResultOf<number>> {
    const dto: EditSkillRequestDto = {
      id: request.id,
      employeeId: request.employeeId,
      skillName: request.skillName,
      skillLevel: request.skillLevel,
      verifiedByEmployeeId: request.verifiedByEmployeeId ?? null,
      verifiedAt: request.verifiedAt ?? null,
    };
    return this.http.put<number, EditSkillRequestDto>(
      `${this.baseUrl}/${request.employeeId}/skills/${request.id}`,
      dto,
    );
  }

  deleteSkill(request: DeleteSkillRequest): Observable<ApiResultOf<void>> {
    return this.http.deleteWithBody<void, { skillIds: number[] }>(
      `${this.baseUrl}/${request.employeeId}/skills`,
      {
        skillIds: request.skillIds,
      },
    );
  }
}
