import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResult } from 'src/app/core/http/contracts/api-result.model';
import { PortfolioManagementRepository } from 'src/app/domains/salon/application/ports/portfolio-management-repository.port';
import { DeletePortfolioItemRequest } from 'src/app/domains/salon/domain/models/portfolio-management.model';

@Injectable({
  providedIn: 'root',
})
export class DeletePortfolioItemUseCase {
  private readonly repo = inject(PortfolioManagementRepository);

  execute(request: DeletePortfolioItemRequest): Observable<ApiResult> {
    return this.repo.deletePortfolioItem(request);
  }
}
