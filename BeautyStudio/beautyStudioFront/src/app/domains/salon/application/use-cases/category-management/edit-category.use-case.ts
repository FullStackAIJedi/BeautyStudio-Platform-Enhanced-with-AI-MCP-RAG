import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { CategoryManagementRepository } from '../../ports/category-management-repository.port';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { EditCategoryRequest } from '../../../domain/models/category-management.model';

@Injectable({ providedIn: 'root' })
export class EditCategoryUseCase {
  private repo = inject(CategoryManagementRepository);

  execute(request: EditCategoryRequest): Observable<ApiResultOf<number>> {
    return this.repo.editCategory(request);
  }
}
