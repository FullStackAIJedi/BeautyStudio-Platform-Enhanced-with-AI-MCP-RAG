import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { PortfolioManagementRepository } from 'src/app/domains/salon/application/ports/portfolio-management-repository.port';
import { CreatePortfolioItemRequest } from 'src/app/domains/salon/domain/models/portfolio-management.model';

@Injectable({
  providedIn: 'root',
})
export class CreatePortfolioItemUseCase {
  private readonly repo = inject(PortfolioManagementRepository);

  execute(request: CreatePortfolioItemRequest): Observable<ApiResultOf<number>> {
    return this.repo.createPortfolioItem(request);
  }
}
