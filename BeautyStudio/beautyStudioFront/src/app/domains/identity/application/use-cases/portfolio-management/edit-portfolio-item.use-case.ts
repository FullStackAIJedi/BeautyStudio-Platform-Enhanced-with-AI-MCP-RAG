import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResult } from 'src/app/core/http/contracts/api-result.model';
import { PortfolioManagementRepository } from 'src/app/domains/salon/application/ports/portfolio-management-repository.port';
import { EditPortfolioItemRequest } from 'src/app/domains/salon/domain/models/portfolio-management.model';

@Injectable({
  providedIn: 'root',
})
export class EditPortfolioItemUseCase {
  private readonly repo = inject(PortfolioManagementRepository);

  execute(request: EditPortfolioItemRequest): Observable<ApiResult> {
    return this.repo.editPortfolioItem(request);
  }
}
