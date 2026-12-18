import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import {
  AddEmployeeCertificationsRequest,
  AddEmployeeSkillsRequest,
  AssignEmployeeToServiceRequest,
  AssignServiceEmployeesRequest,
  AssignServiceEmployeesResponse,
  DeleteEmployeeCertificationsRequest,
  DeleteEmployeeSkillsRequest,
  EmployeeDetails,
  EmployeeSearchResult,
  EmployeeServices,
  SearchEmployeesRequest,
  ServiceEmployees,
  UpdateEmployeeProfileRequest,
} from '../../domain/models/employee-management.model';

@Injectable({ providedIn: 'root' })
export class EmployeeManagementApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5000/api/salon/employees';

  searchEmployees(
    request: SearchEmployeesRequest,
    isPublic = false,
  ): Observable<ApiResultOf<EmployeeSearchResult>> {
    let params = new HttpParams();
    if (request.search != null) params = params.set('Search', request.search);
    if (request.roleId != null) params = params.set('RoleId', request.roleId);
    if (request.page != null) params = params.set('Page', request.page);

    const url = isPublic ? `${this.baseUrl}/public` : this.baseUrl;
    return this.http.get<ApiResultOf<EmployeeSearchResult>>(url, {
      params,
      withCredentials: true,
    });
  }

  getEmployeeDetails(id: number): Observable<ApiResultOf<EmployeeDetails>> {
    return this.http.get<ApiResultOf<EmployeeDetails>>(`${this.baseUrl}/${id}`, {
      withCredentials: true,
    });
  }

  updateEmployeeProfile(request: UpdateEmployeeProfileRequest): Observable<ApiResultOf<void>> {
    return this.http.put<ApiResultOf<void>>(`${this.baseUrl}/me`, request, {
      withCredentials: true,
    });
  }

  getEmployeeServices(id: number): Observable<ApiResultOf<EmployeeServices>> {
    return this.http.get<ApiResultOf<EmployeeServices>>(`${this.baseUrl}/${id}/services`, {
      withCredentials: true,
    });
  }

  getServiceEmployees(serviceId: number): Observable<ApiResultOf<ServiceEmployees>> {
    return this.http.get<ApiResultOf<ServiceEmployees>>(`${this.baseUrl}/${serviceId}/employees`, {
      withCredentials: true,
    });
  }

  assignServiceEmployees(
    request: AssignServiceEmployeesRequest,
  ): Observable<ApiResultOf<AssignServiceEmployeesResponse>> {
    return this.http.put<ApiResultOf<AssignServiceEmployeesResponse>>(
      `${this.baseUrl}/${request.serviceId}/employees`,
      request,
      { withCredentials: true },
    );
  }

  assignEmployeeToService(request: AssignEmployeeToServiceRequest): Observable<ApiResultOf<void>> {
    return this.http.post<ApiResultOf<void>>(
      `${this.baseUrl}/${request.serviceId}/employees/${request.employeeId}`,
      request,
      { withCredentials: true },
    );
  }

  removeEmployeeFromService(serviceId: number, employeeId: number): Observable<ApiResultOf<void>> {
    return this.http.delete<ApiResultOf<void>>(
      `${this.baseUrl}/${serviceId}/employees/${employeeId}`,
      { withCredentials: true },
    );
  }

  addEmployeeSkills(request: AddEmployeeSkillsRequest): Observable<ApiResultOf<void>> {
    return this.http.post<ApiResultOf<void>>(
      `${this.baseUrl}/${request.employeeId}/skills`,
      request,
      { withCredentials: true },
    );
  }

  deleteEmployeeSkills(request: DeleteEmployeeSkillsRequest): Observable<ApiResultOf<void>> {
    return this.http.delete<ApiResultOf<void>>(`${this.baseUrl}/${request.employeeId}/skills`, {
      body: request,
      withCredentials: true,
    });
  }

  addEmployeeCertifications(
    request: AddEmployeeCertificationsRequest,
  ): Observable<ApiResultOf<void>> {
    return this.http.post<ApiResultOf<void>>(
      `${this.baseUrl}/${request.employeeId}/certifications`,
      request,
      { withCredentials: true },
    );
  }

  deleteEmployeeCertifications(
    request: DeleteEmployeeCertificationsRequest,
  ): Observable<ApiResultOf<void>> {
    return this.http.delete<ApiResultOf<void>>(
      `${this.baseUrl}/${request.employeeId}/certifications`,
      { body: request, withCredentials: true },
    );
  }
}
