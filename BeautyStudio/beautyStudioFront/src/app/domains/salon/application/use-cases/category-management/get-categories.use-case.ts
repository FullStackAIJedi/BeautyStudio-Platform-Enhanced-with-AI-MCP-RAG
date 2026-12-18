import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { CategoryManagementRepository } from '../../ports/category-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { CategoriesPagedResultDto } from '../../../infrastructure/api/dtos/category-management.dto';
import { CategoryPaginationRequest } from '../../../domain/models/category-management.model';

@Injectable({ providedIn: 'root' })
export class GetCategoriesUseCase {
  private repo = inject(CategoryManagementRepository);

  execute(request: CategoryPaginationRequest): Observable<ApiResultOf<CategoriesPagedResultDto>> {
    return this.repo.getCategories(request);
  }
}
