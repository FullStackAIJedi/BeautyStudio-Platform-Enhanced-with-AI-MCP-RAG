import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { CategoryManagementRepository } from '../../application/ports/category-management-repository.port';
import { CategoryManagementApi } from '../api/category-management.api';

import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { CategoriesPagedResultDto } from '../api/dtos/category-management.dto';
import {
  CategoryPaginationRequest,
  CreateCategoryRequest,
  DeleteCategoryRequest,
  EditCategoryRequest,
} from '../../domain/models/category-management.model';

@Injectable({ providedIn: 'root' })
export class CategoryManagementApiRepository extends CategoryManagementRepository {
  private api = inject(CategoryManagementApi);

  getCategories(
    request: CategoryPaginationRequest,
  ): Observable<ApiResultOf<CategoriesPagedResultDto>> {
    return this.api.getCategories(request);
  }

  override createCategory(request: CreateCategoryRequest): Observable<ApiResultOf<number>> {
    return this.api.createCategory(request);
  }

  override editCategory(request: EditCategoryRequest): Observable<ApiResultOf<number>> {
    return this.api.editCategory(request);
  }

  override deleteCategory(request: DeleteCategoryRequest): Observable<ApiResultOf<void>> {
    return this.api.deleteCategory(request);
  }
}
