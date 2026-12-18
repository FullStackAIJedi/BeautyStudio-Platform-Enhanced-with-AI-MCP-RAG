export interface CategoryPaginationRequest {
  page: number;
  pageSize: number;
  search?: string;
}

export interface Category {
  id: number;
  name: string;
  description: string;
  isActive: boolean;
}

export interface CreateCategoryRequest {
  name: string;
  description: string;
  isActive: boolean;
}

export interface EditCategoryRequest {
  id: number;
  name: string;
  description: string;
  isActive: boolean;
}

export interface DeleteCategoryRequest {
  id: number;
}
