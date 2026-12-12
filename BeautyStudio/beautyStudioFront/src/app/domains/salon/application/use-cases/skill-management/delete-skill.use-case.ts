import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SkillManagementRepository } from '../../ports/skill-мanagement-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { DeleteSkillRequest } from '../../../domain/models/skill.model';

@Injectable({ providedIn: 'root' })
export class DeleteSkillUseCase {
  private repo = inject(SkillManagementRepository);

  execute(request: DeleteSkillRequest): Observable<ApiResultOf<void>> {
    return this.repo.deleteSkill(request);
  }
}
