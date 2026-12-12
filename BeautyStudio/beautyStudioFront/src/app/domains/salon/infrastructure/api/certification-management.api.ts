import { Injectable, inject } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { BaseHttpService } from 'src/app/core/http/base-http.service';
import { API_CONFIG } from 'src/app/core/http/api.config';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';

import {
  CertificationPaginationRequest,
  CreateCertificationRequest,
  EditCertificationRequest,
  DeleteCertificationRequest,
} from '../../domain/models/certification.model';
import {
  CreateCertificationRequestDto,
  DeleteCertificationRequestDto,
  EditCertificationRequestDto,
  EmployeeCertificationsOutputDto,
  EmployeeCertificationsPagedResultDto,
} from './dtos/certification-management.dto';

@Injectable({ providedIn: 'root' })
export class CertificationМanagementApi {
  private readonly http = inject(BaseHttpService);
  private readonly baseUrl = `${API_CONFIG.salon}/employees`;

  getCertifications(
    request: CertificationPaginationRequest,
  ): Observable<ApiResultOf<EmployeeCertificationsPagedResultDto>> {
    const params = new HttpParams()
      .set('page', request.page.toString())
      .set('search', request.search ?? '');

    return this.http.get<EmployeeCertificationsPagedResultDto>(
      `${this.baseUrl}/certifications`,
      params,
    );
  }

  getEmployeeCertificationsById(
    employeeId: number,
    page: number,
    search?: string,
  ): Observable<ApiResultOf<EmployeeCertificationsOutputDto>> {
    return this.http.get<EmployeeCertificationsOutputDto>(
      `${this.baseUrl}/my-certifications/${employeeId}?page=${page}&search=${encodeURIComponent(search ?? '')}`,
    );
  }

  createCertification(request: CreateCertificationRequest): Observable<ApiResultOf<number>> {
    const dto: CreateCertificationRequestDto = {
      employeeId: request.employeeId,
      title: request.title,
      issuer: request.issuer ?? null,
      certificateNumber: request.certificateNumber ?? null,
      issuedAt: request.issuedAt ?? null,
      expiresAt: request.expiresAt ?? null,
      documentUrl: request.documentUrl ?? null,
    };
    return this.http.post<number, CreateCertificationRequestDto>(
      `${this.baseUrl}/${request.employeeId}/certifications`,
      dto,
    );
  }

  editCertification(request: EditCertificationRequest): Observable<ApiResultOf<number>> {
    const dto: EditCertificationRequestDto = {
      id: request.id,
      employeeId: request.employeeId,
      title: request.title,
      issuer: request.issuer ?? null,
      certificateNumber: request.certificateNumber ?? null,
      issuedAt: request.issuedAt ?? null,
      expiresAt: request.expiresAt ?? null,
      documentUrl: request.documentUrl ?? null,
      isVerified: request.isVerified ?? null,
    };
    return this.http.put<number, EditCertificationRequestDto>(
      `${this.baseUrl}/${request.employeeId}/certifications/${request.id}`,
      dto,
    );
  }

  deleteCertification(request: DeleteCertificationRequest): Observable<ApiResultOf<void>> {
    return this.http.deleteWithBody<
      void,
      {
        employeeId: number;
        certificationIds: number[];
      }
    >(`${this.baseUrl}/${request.employeeId}/certifications`, {
      employeeId: request.employeeId,
      certificationIds: request.certificationIds,
    });
  }
}
