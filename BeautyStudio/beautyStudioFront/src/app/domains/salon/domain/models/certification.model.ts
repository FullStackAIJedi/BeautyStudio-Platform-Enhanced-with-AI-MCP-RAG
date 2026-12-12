export interface Certification {
  id: number;
  employeeId: number;
  title: string;
  issuer: string | null;
  certificateNumber: string | null;
  issuedAt: string | null;
  expiresAt: string | null;
  documentUrl: string | null;
  isVerified: boolean;
}

export interface CertificationPaginationRequest {
  page: number;
  pageSize: number;
  search?: string;
}

export interface CreateCertificationRequest {
  employeeId: number;
  title: string;
  issuer?: string | null;
  certificateNumber?: string | null;
  issuedAt?: string | null;
  expiresAt?: string | null;
  documentUrl?: string | null;
}

export interface EditCertificationRequest {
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

export interface DeleteCertificationRequest {
  employeeId: number;
  certificationIds: number[];
}
