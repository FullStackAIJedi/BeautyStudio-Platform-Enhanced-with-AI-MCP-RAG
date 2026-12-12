export interface PortfolioPaginationRequest {
  page: number;
  pageSize: number;
  search: string;
}

export interface CreatePortfolioItemRequest {
  employeeId: number;
  serviceId: number | null;
  title: string;
  description: string;
  locationId: number;

  imageUrl1: string;
  imageUrl2: string | null;
  imageUrl3: string | null;
  imageUrl4: string | null;
  imageUrl5: string | null;
  imageUrl6: string | null;

  serviceDate: string;
  tagIds: number[];
}

export interface EditPortfolioItemRequest {
  id: number;
  employeeId: number;

  title: string | null;
  description: string | null;

  serviceId: number | null;
  locationId: number | null;

  imageUrl1: string | null;
  imageUrl2: string | null;
  imageUrl3: string | null;
  imageUrl4: string | null;
  imageUrl5: string | null;
  imageUrl6: string | null;

  serviceDate: string | null;
}

export interface DeletePortfolioItemRequest {
  employeeId: number;
  id: number;
}
