import { Observable } from 'rxjs';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import { CategoriesPagedResultDto } from '../../infrastructure/api/dtos/category-management.dto';
import {
  CategoryPaginationRequest,
  CreateCategoryRequest,
  DeleteCategoryRequest,
  EditCategoryRequest,
} from '../../domain/models/category-management.model';

export abstract class CategoryManagementRepository {
  abstract getCategories(
    request: CategoryPaginationRequest,
  ): Observable<ApiResultOf<CategoriesPagedResultDto>>;

  abstract createCategory(request: CreateCategoryRequest): Observable<ApiResultOf<number>>;

  abstract editCategory(request: EditCategoryRequest): Observable<ApiResultOf<number>>;

  abstract deleteCategory(request: DeleteCategoryRequest): Observable<ApiResultOf<void>>;
}
