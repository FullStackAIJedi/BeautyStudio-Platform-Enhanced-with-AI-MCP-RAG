export interface PortfolioTagDto {
  id: number;
  name: string;
}

export interface PortfolioItemDto {
  id: number;
  employeeId: number;

  firstName: string;
  lastName: string;

  serviceId: number | null;
  title: string;
  description: string;
  locationId: number;

  imageUrl1: string;
  imageUrl2?: string | null;
  imageUrl3?: string | null;
  imageUrl4?: string | null;
  imageUrl5?: string | null;
  imageUrl6?: string | null;

  serviceDate: string;

  tags: PortfolioTagDto[];
}

export interface PortfolioItemsPagedResultDto {
  data: PortfolioItemDto[];
  page: number;
  pageSize: number;
  hasNextPage: boolean;
}

export interface CreatePortfolioItemRequestDto {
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

export interface EditPortfolioItemRequestDto {
  employeeId: number;
  id: number;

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
