export interface ServicePaginationRequest {
  page: number;
  pageSize: number;
  search?: string;
}

export interface Service {
  id: number;
  name: string;
  description: string;
  categoryId: number;
  isAvailable: boolean;
}

export interface ServicePaginationRequest {
  page: number;
  pageSize: number;
  search?: string;
}

export interface CreateServiceRequest {
  name: string;
  description: string;
  categoryId: number;
  locationId: number;
  locationServiceId: number;
  price: number;
  durationMinutes: number;
  isAvailable: boolean;
}

export interface EditServiceRequest {
  id: number;
  name: string;
  description: string;
  categoryId: number;
  locationServiceId: number;
  locationId: number;
  price: number;
  durationMinutes: number;
  isAvailable: boolean;
}

export interface DeleteServiceRequest {
  id: number;
}

export interface ServiceEmployee {
  id: number;
  userId: number;
  firstName: string;
  lastName: string;
  userName: string;
  email: string;
  phoneNumber: string;
  roleId: number;
  locationId: number | null;
  bio: string | null;
  profilePhotoUrl: string | null;
  experienceYears: number;
  employmentStatus: number;
  canReceiveAppointments: boolean;
  isVisibleInBooking: boolean;
  points: number;
}
