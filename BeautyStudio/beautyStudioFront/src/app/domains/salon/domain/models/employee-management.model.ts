import { PortfolioItemDto } from '../../infrastructure/api/dtos/portfolio-management.dto';

export interface SearchEmployeesRequest {
  search?: string | null;
  roleId?: number | null;
  page?: number;
}

export interface UpdateEmployeeProfileRequest {
  firstName?: string | null;
  lastName?: string | null;
  bio?: string | null;

  email?: string | null;
  userName?: string | null;
  phoneNumber?: string | null;

  profilePhotoUrl?: string | null;
  experienceYears?: number | null;
  employmentStatus?: number | null;
  canReceiveAppointments?: boolean | null;
  isVisibleInBooking?: boolean | null;
}

export interface AssignServiceEmployeesRequest {
  serviceId: number;
  employeeIds: number[];
}

export interface AssignServiceEmployeesResponse {
  succeeded: boolean;
  errors: string[];
}

export interface AssignEmployeeToServiceRequest {
  serviceId: number;
  employeeId: number;
}

export interface SkillDto {
  skillName: string;
  skillLevel: number;
}

export interface AddEmployeeSkillsRequest {
  employeeId: number;
  skillName: string;
  skillLevel: number;
}

export interface DeleteEmployeeSkillsRequest {
  employeeId: number;
  skillIds: number[];
}

export interface CertificationDto {
  title: string;
  firstName: string;
  lastName: string;
  issuer?: string | null;
  certificateNumber?: string | null;
  issuedAt?: string | null;
  expiresAt?: string | null;
  documentUrl?: string | null;
}

export interface AddEmployeeCertificationsRequest {
  employeeId: number;
  title: string;
  issuer?: string | null;
  certificateNumber?: string | null;
  issuedAt?: string | null;
  expiresAt?: string | null;
  documentUrl?: string | null;
}

export interface DeleteEmployeeCertificationsRequest {
  employeeId: number;
  certificationIds: number[];
}

export interface Employee {
  id: number;
  userId: number;
  firstName: string;
  lastName: string;

  email: string;
  userName: string;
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

  certifications: CertificationDto[];
  skills: SkillDto[];
  portfolio: PortfolioItemDto[];
  location: LocationDto;
}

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
}

export interface EmployeeDetails extends Employee {
  totalPortfolioItems: number;
}

export interface EmployeeSearchResult {
  employees: Employee[];
  page: number;
  totalPages: number;
}

export interface EmployeeService {
  id: number;
  name: string;
  description: string;
  durationMinutes: number;
  price: number;
  categoryId: number;
  categoryName: string;
  categoryDescription: string;
}

export type EmployeeServices = EmployeeService[];

export type ServiceEmployees = Employee[];
