import { inject, Injectable } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  PortfolioPaginationRequest,
  CreatePortfolioItemRequest,
  EditPortfolioItemRequest,
  DeletePortfolioItemRequest,
} from '../../domain/models/portfolio-management.model';

import {
  PortfolioItemsPagedResultDto,
  CreatePortfolioItemRequestDto,
  EditPortfolioItemRequestDto,
} from './dtos/portfolio-management.dto';
import { BaseHttpService } from 'src/app/core/http/base-http.service';
import { API_CONFIG } from 'src/app/core/http/api.config';
import { ApiResult, ApiResultOf } from 'src/app/core/http/contracts/api-result.model';

@Injectable({
  providedIn: 'root',
})
export class PortfolioManagementApi {
  private readonly http = inject(BaseHttpService);

  private readonly baseUrl = `${API_CONFIG.salon}/employees`;

  // ======================================
  // GET PORTFOLIO ITEMS
  // ======================================

  // getPortfolioItems(
  //   request: PortfolioPaginationRequest,
  // ): Observable<ApiResultOf<PortfolioItemsPagedResultDto>> {
  //   const params = new HttpParams()
  //     .set('page', request.page.toString())
  //     .set('pageSize', request.pageSize.toString())
  //     .set('search', request.search ?? '');

  //   return this.http.get<PortfolioItemsPagedResultDto>(`${this.baseUrl}/portfolio`, params);
  // }
  getPortfolioItems(
    employeeId: number,
    request: PortfolioPaginationRequest,
  ): Observable<ApiResultOf<PortfolioItemsPagedResultDto>> {
    const params = new HttpParams()
      .set('page', request.page.toString())
      .set('pageSize', request.pageSize.toString())
      .set('search', request.search ?? '');

    return this.http.get<PortfolioItemsPagedResultDto>(
      `${this.baseUrl}/${employeeId}/portfolio`,
      params,
    );
  }

  // ======================================
  // CREATE PORTFOLIO ITEM
  // ======================================

  createPortfolioItem(request: CreatePortfolioItemRequest): Observable<ApiResultOf<number>> {
    const dto: CreatePortfolioItemRequestDto = {
      employeeId: request.employeeId,
      serviceId: request.serviceId,
      title: request.title,
      description: request.description,
      locationId: request.locationId,

      imageUrl1: request.imageUrl1,
      imageUrl2: request.imageUrl2,
      imageUrl3: request.imageUrl3,
      imageUrl4: request.imageUrl4,
      imageUrl5: request.imageUrl5,
      imageUrl6: request.imageUrl6,

      serviceDate: request.serviceDate,
      tagIds: request.tagIds,
    };

    return this.http.post<number, CreatePortfolioItemRequestDto>(
      `${this.baseUrl}/${request.employeeId}/portfolio`,
      dto,
    );
  }

  // ======================================
  // EDIT PORTFOLIO ITEM
  // ======================================

  editPortfolioItem(request: EditPortfolioItemRequest): Observable<ApiResult> {
    const dto: EditPortfolioItemRequestDto = {
      employeeId: request.employeeId,
      id: request.id,

      title: request.title,
      description: request.description,

      serviceId: request.serviceId,
      locationId: request.locationId,

      imageUrl1: request.imageUrl1,
      imageUrl2: request.imageUrl2,
      imageUrl3: request.imageUrl3,
      imageUrl4: request.imageUrl4,
      imageUrl5: request.imageUrl5,
      imageUrl6: request.imageUrl6,

      serviceDate: request.serviceDate,
    };

    return this.http.put<void, EditPortfolioItemRequestDto>(
      `${this.baseUrl}/${request.employeeId}/portfolio/${request.id}`,
      dto,
    );
  }

  // ======================================
  // DELETE PORTFOLIO ITEM
  // ======================================

  deletePortfolioItem(request: DeletePortfolioItemRequest): Observable<ApiResult> {
    const url = `${this.baseUrl}/${request.employeeId}/portfolio/${request.id}`;

    return this.http.delete<void>(url);
  }
}
