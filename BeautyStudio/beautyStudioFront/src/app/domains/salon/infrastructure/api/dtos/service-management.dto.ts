export interface ServicesPagedResultDto {
  data: ServiceDto[];
  page: number;
  pageSize: number;
  hasNextPage: boolean;
}

export interface ServiceDto {
  id: number;
  name: string;
  description: string;
  categoryId: number;
  categoryName: string;
  isAvailable: boolean;
  price: number;
  durationMinutes: number;

  locationServiceId: number;
  locationId: number;
  locationName: string;
  locationAddress: string;
  locationCity: string;
  locationCountry: string;
  locationPhone: string;
  locationTimeZone: string;
  locationWorkingHours: string;
  locationIsAvailable: boolean;
  locationCreatedAt: string;
  locationUpdatedAt: string | null;
}

export interface ServicesPagedResultDto {
  data: ServiceDto[];
  page: number;
  pageSize: number;
  hasNextPage: boolean;
}

export interface CreateServiceRequestDto {
  name: string;
  description: string;
  categoryId: number;
  locationId: number;
  isAvailable: boolean;
  price: number;
  durationMinutes: number;
}

export interface EditServiceRequestDto {
  id: number;
  name: string;
  description: string;
  categoryId: number;
  locationId: number;
  locationServiceId: number;
  isAvailable: boolean;
  price: number;
  durationMinutes: number;
}
