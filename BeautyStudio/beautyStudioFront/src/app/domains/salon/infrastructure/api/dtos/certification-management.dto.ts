export interface CertificationDto {
  id: number;
  employeeId: number;
  firstName: string;
  lastName: string;
  title: string;
  issuer: string | null;
  certificateNumber: string | null;
  issuedAt: string | null;
  expiresAt: string | null;
  documentUrl: string | null;
  isVerified: boolean;
}

export interface EmployeeCertificationsPagedResultDto {
  data: CertificationDto[];
  page: number;
  pageSize: number;
  hasNextPage: boolean;
}

export interface CreateCertificationRequestDto {
  employeeId: number;
  title: string;
  issuer?: string | null;
  certificateNumber?: string | null;
  issuedAt?: string | null;
  expiresAt?: string | null;
  documentUrl?: string | null;
}

export interface EditCertificationRequestDto {
  id: number;
  employeeId: number;
  title: string;
  issuer?: string | null;
  certificateNumber?: string | null;
  issuedAt?: string | null;
  expiresAt?: string | null;
  documentUrl?: string | null;
  isVerified?: boolean | null;
}

export interface DeleteCertificationRequestDto {
  employeeId: number;
  certificationIds: number[];
}

export interface EmployeeCertificationOutputDto {
  id: number;
  firstName: string;
  lastName: string;
  title: string;
  issuer: string | null;
  certificateNumber: string | null;
  issuedAt: string | null;
  expiresAt: string | null;
  documentUrl: string | null;
  isVerified: boolean;
}

export interface EmployeeCertificationsOutputDto {
  data: EmployeeCertificationOutputDto[];
  page: number;
  pageSize: number;
  hasNextPage: boolean;
}
