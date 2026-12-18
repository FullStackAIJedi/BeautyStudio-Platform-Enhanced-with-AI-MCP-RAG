export interface LocationPaginationRequest {
  page: number;
  pageSize: number;
  search?: string;
}

export interface CreateLocationRequest {
  name: string;
  address: string;
  city: string;
  country: string;
  phone: string;
  timeZone: string;
  workingHours: string;
  isAvailable: boolean;
}

export interface UpdateLocationRequest {
  name: string;
  address: string;
  city: string;
  country: string;
  phone: string;
  timeZone: string;
  workingHours: string;
  isAvailable: boolean;
}
