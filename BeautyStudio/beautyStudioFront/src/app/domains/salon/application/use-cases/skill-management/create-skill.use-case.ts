import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SkillManagementRepository } from '../../ports/skill-мanagement-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { CreateSkillRequest } from '../../../domain/models/skill.model';

@Injectable({ providedIn: 'root' })
export class CreateSkillUseCase {
  private repo = inject(SkillManagementRepository);

  execute(request: CreateSkillRequest): Observable<ApiResultOf<number>> {
    return this.repo.createSkill(request);
  }
}
