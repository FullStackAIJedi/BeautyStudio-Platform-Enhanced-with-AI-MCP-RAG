import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';
import { EmployeeManagementRepository } from '../../application/ports/employee-management-repository.port';
import { EmployeeManagementApi } from '../api/employee-management.api';
import { ApiResultOf } from 'src/app/core/http/contracts/api-result.model';
import {
  AddEmployeeCertificationsRequest,
  AddEmployeeSkillsRequest,
  AssignEmployeeToServiceRequest,
  AssignServiceEmployeesRequest,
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
export class EmployeeManagementApiRepository extends EmployeeManagementRepository {
  private readonly api = inject(EmployeeManagementApi);

  private ensureSuccess<T>(response: ApiResultOf<T>, fallback: string): ApiResultOf<T> {
    if (!response.succeeded) {
      throw new Error(response.errors?.[0] ?? fallback);
    }
    return response;
  }

  override searchEmployees(
    request: SearchEmployeesRequest,
    isPublic = false,
  ): Observable<ApiResultOf<EmployeeSearchResult>> {
    return this.api
      .searchEmployees(request, isPublic)
      .pipe(map((response) => this.ensureSuccess(response, 'Failed to search employees')));
  }

  override getEmployeeDetails(id: number): Observable<ApiResultOf<EmployeeDetails>> {
    return this.api
      .getEmployeeDetails(id)
      .pipe(map((response) => this.ensureSuccess(response, 'Failed to load employee details')));
  }

  override updateEmployeeProfile(request: UpdateEmployeeProfileRequest): Observable<void> {
    return this.api.updateEmployeeProfile(request).pipe(
      map((response) => {
        this.ensureSuccess(response, 'Failed to update employee profile');
        return undefined;
      }),
    );
  }

  override getEmployeeServices(id: number): Observable<ApiResultOf<EmployeeServices>> {
    return this.api
      .getEmployeeServices(id)
      .pipe(map((response) => this.ensureSuccess(response, 'Failed to load employee services')));
  }

  override getServiceEmployees(serviceId: number): Observable<ApiResultOf<ServiceEmployees>> {
    return this.api
      .getServiceEmployees(serviceId)
      .pipe(map((response) => this.ensureSuccess(response, 'Failed to load service employees')));
  }

  override assignServiceEmployees(request: AssignServiceEmployeesRequest): Observable<void> {
    return this.api.assignServiceEmployees(request).pipe(
      map((response) => {
        this.ensureSuccess(response, 'Failed to assign employees to service');
        return undefined;
      }),
    );
  }

  override assignEmployeeToService(request: AssignEmployeeToServiceRequest): Observable<void> {
    return this.api.assignEmployeeToService(request).pipe(
      map((response) => {
        this.ensureSuccess(response, 'Failed to assign employee to service');
        return undefined;
      }),
    );
  }

  override removeEmployeeFromService(serviceId: number, employeeId: number): Observable<void> {
    return this.api.removeEmployeeFromService(serviceId, employeeId).pipe(
      map((response) => {
        this.ensureSuccess(response, 'Failed to remove employee from service');
        return undefined;
      }),
    );
  }

  override addEmployeeSkills(request: AddEmployeeSkillsRequest): Observable<void> {
    return this.api.addEmployeeSkills(request).pipe(
      map((response) => {
        this.ensureSuccess(response, 'Failed to add employee skills');
        return undefined;
      }),
    );
  }

  override deleteEmployeeSkills(request: DeleteEmployeeSkillsRequest): Observable<void> {
    return this.api.deleteEmployeeSkills(request).pipe(
      map((response) => {
        this.ensureSuccess(response, 'Failed to delete employee skills');
        return undefined;
      }),
    );
  }

  override addEmployeeCertifications(request: AddEmployeeCertificationsRequest): Observable<void> {
    return this.api.addEmployeeCertifications(request).pipe(
      map((response) => {
        this.ensureSuccess(response, 'Failed to add employee certifications');
        return undefined;
      }),
    );
  }

  override deleteEmployeeCertifications(
    request: DeleteEmployeeCertificationsRequest,
  ): Observable<void> {
    return this.api.deleteEmployeeCertifications(request).pipe(
      map((response) => {
        this.ensureSuccess(response, 'Failed to delete employee certifications');
        return undefined;
      }),
    );
  }
}
