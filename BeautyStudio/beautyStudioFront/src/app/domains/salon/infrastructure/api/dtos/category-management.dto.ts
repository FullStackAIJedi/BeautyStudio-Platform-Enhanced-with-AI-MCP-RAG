export interface CategoryDto {
  id: number;
  name: string;
  description: string;
  isActive: boolean;
}

export interface CategoriesPagedResultDto {
  data: CategoryDto[];
  page: number;
  pageSize: number;
  hasNextPage: boolean;
}

export interface CategoryDto {
  id: number;
  name: string;
  description: string;
  isActive: boolean;
}

export interface CategoryPagedResultDto {
  data: CategoryDto[];
  page: number;
  pageSize: number;
  hasNextPage: boolean;
}

export interface CreateCategoryRequestDto {
  name: string;
  description: string;
  isActive: boolean;
}

export interface EditCategoryRequestDto {
  id: number;
  name: string;
  description: string;
  isActive: boolean;
}
