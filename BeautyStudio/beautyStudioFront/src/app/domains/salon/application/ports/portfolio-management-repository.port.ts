import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { PortfolioItemsPagedResultDto } from '../../infrastructure/api/dtos/portfolio-management.dto';
import {
  CreatePortfolioItemRequest,
  DeletePortfolioItemRequest,
  EditPortfolioItemRequest,
  PortfolioPaginationRequest,
} from '../../domain/models/portfolio-management.model';
import { ApiResult, ApiResultOf } from 'src/app/core/http/contracts/api-result.model';

@Injectable()
export abstract class PortfolioManagementRepository {
  abstract getPortfolioItems(
    employeeId: number,
    request: PortfolioPaginationRequest,
  ): Observable<ApiResultOf<PortfolioItemsPagedResultDto>>;

  abstract createPortfolioItem(
    request: CreatePortfolioItemRequest,
  ): Observable<ApiResultOf<number>>;

  abstract editPortfolioItem(request: EditPortfolioItemRequest): Observable<ApiResult>;
  abstract deletePortfolioItem(request: DeletePortfolioItemRequest): Observable<ApiResult>;
}
