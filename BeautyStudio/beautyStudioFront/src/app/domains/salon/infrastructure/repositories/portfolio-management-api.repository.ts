import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import {
  PortfolioPaginationRequest,
  CreatePortfolioItemRequest,
  EditPortfolioItemRequest,
  DeletePortfolioItemRequest,
} from '../../domain/models/portfolio-management.model';

import { PortfolioItemsPagedResultDto } from '../api/dtos/portfolio-management.dto';

import { PortfolioManagementApi } from '../api/portfolio-management.api';
import { PortfolioManagementRepository } from '../../application/ports/portfolio-management-repository.port';
import { ApiResult, ApiResultOf } from 'src/app/core/http/contracts/api-result.model';

@Injectable({
  providedIn: 'root',
})
export class PortfolioManagementApiRepository extends PortfolioManagementRepository {
  private readonly api = inject(PortfolioManagementApi);

  getPortfolioItems(
    employeeId: number,
    request: PortfolioPaginationRequest,
  ): Observable<ApiResultOf<PortfolioItemsPagedResultDto>> {
    return this.api.getPortfolioItems(employeeId, request);
  }

  createPortfolioItem(request: CreatePortfolioItemRequest): Observable<ApiResultOf<number>> {
    return this.api.createPortfolioItem(request);
  }

  editPortfolioItem(request: EditPortfolioItemRequest): Observable<ApiResult> {
    return this.api.editPortfolioItem(request);
  }

  deletePortfolioItem(request: DeletePortfolioItemRequest): Observable<ApiResult> {
    return this.api.deletePortfolioItem(request);
  }
}
