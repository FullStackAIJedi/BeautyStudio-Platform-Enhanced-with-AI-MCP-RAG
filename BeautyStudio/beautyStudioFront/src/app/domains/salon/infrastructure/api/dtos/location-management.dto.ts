export interface LocationDto {
  id: number;
  name: string;
  address: string;
  city: string;
  country: string;
  phone: string;
  timeZone: string;
  workingHours: string;
  isAvailable: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface LocationsPagedResultDto {
  data: LocationDto[];
  page: number;
  pageSize: number;
  hasNextPage: boolean;
}

export interface WorkingHoursDay {
  key: string;
  label: string;
  start: string;
  end: string;
  closed: boolean;
}
