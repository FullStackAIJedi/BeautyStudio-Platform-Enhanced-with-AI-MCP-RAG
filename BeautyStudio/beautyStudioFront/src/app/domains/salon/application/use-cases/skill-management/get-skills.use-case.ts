import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SkillManagementRepository } from '../../ports/skill-мanagement-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { PagedResult } from 'src/app/shared/pagination/paged-result';
import { SkillPaginationRequest } from '../../../domain/models/skill.model';
import { SkillDto } from '../../../infrastructure/api/dtos/skill-management.dto';

@Injectable({ providedIn: 'root' })
export class GetSkillsUseCase {
  private repo = inject(SkillManagementRepository);

  execute(request: SkillPaginationRequest): Observable<ApiResultOf<PagedResult<SkillDto>>> {
    return this.repo.getSkills(request);
  }
}
