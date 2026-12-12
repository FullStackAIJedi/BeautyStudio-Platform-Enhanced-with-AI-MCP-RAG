import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { PortfolioManagementRepository } from 'src/app/domains/salon/application/ports/portfolio-management-repository.port';
import { PortfolioPaginationRequest } from 'src/app/domains/salon/domain/models/portfolio-management.model';
import { PortfolioItemsPagedResultDto } from 'src/app/domains/salon/infrastructure/api/dtos/portfolio-management.dto';

@Injectable({
  providedIn: 'root',
})
export class GetPortfolioItemsUseCase {
  private readonly repo = inject(PortfolioManagementRepository);

  execute(
    employeeId: number,
    request: PortfolioPaginationRequest,
  ): Observable<ApiResultOf<PortfolioItemsPagedResultDto>> {
    return this.repo.getPortfolioItems(employeeId, request);
  }
}
