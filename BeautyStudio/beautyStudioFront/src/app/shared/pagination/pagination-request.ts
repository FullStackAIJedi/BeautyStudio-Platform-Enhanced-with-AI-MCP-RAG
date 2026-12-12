export interface PaginationRequest {
  page: number;
  pageSize: number;
  search?: string;
  roleLevel?: number;
}
