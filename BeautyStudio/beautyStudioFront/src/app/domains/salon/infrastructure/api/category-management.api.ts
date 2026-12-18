import { Injectable, inject } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { BaseHttpService } from 'src/app/core/http/base-http.service';
import { API_CONFIG } from 'src/app/core/http/api.config';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';

import {
  CategoriesPagedResultDto,
  CreateCategoryRequestDto,
  EditCategoryRequestDto,
} from './dtos/category-management.dto';
import {
  CategoryPaginationRequest,
  CreateCategoryRequest,
  DeleteCategoryRequest,
  EditCategoryRequest,
} from '../../domain/models/category-management.model';

@Injectable({ providedIn: 'root' })
export class CategoryManagementApi {
  private readonly http = inject(BaseHttpService);
  private readonly baseUrl = `${API_CONFIG.salon}/categories`;

  getCategories(
    request: CategoryPaginationRequest,
  ): Observable<ApiResultOf<CategoriesPagedResultDto>> {
    const params = new HttpParams()
      .set('page', request.page.toString())
      .set('pageSize', request.pageSize.toString())
      .set('search', request.search ?? '');

    return this.http.get<CategoriesPagedResultDto>(`${this.baseUrl}`, params);
  }

  createCategory(request: CreateCategoryRequest): Observable<ApiResultOf<number>> {
    const dto: CreateCategoryRequestDto = {
      name: request.name,
      description: request.description,
      isActive: request.isActive,
    };

    return this.http.post<number, CreateCategoryRequestDto>(this.baseUrl, dto);
  }

  editCategory(request: EditCategoryRequest): Observable<ApiResultOf<number>> {
    const dto: EditCategoryRequestDto = {
      id: request.id,
      name: request.name,
      description: request.description,
      isActive: request.isActive,
    };

    return this.http.put<number, EditCategoryRequestDto>(`${this.baseUrl}/${request.id}`, dto);
  }

  deleteCategory(request: DeleteCategoryRequest): Observable<ApiResultOf<void>> {
    return this.http.delete<void>(`${this.baseUrl}/${request.id}`);
  }
}
