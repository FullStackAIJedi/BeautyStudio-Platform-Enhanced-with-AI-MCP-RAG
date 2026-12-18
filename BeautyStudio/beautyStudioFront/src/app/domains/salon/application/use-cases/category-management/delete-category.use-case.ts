import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { CategoryManagementRepository } from '../../ports/category-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { DeleteCategoryRequest } from '../../../domain/models/category-management.model';

@Injectable({ providedIn: 'root' })
export class DeleteCategoryUseCase {
  private repo = inject(CategoryManagementRepository);

  execute(request: DeleteCategoryRequest): Observable<ApiResultOf<void>> {
    return this.repo.deleteCategory(request);
  }
}
