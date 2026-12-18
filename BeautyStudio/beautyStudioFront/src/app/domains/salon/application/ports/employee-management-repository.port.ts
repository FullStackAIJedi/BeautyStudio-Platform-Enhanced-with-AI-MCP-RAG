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

export abstract class EmployeeManagementRepository {
  abstract searchEmployees(
    request: SearchEmployeesRequest,
    isPublic?: boolean,
  ): Observable<ApiResultOf<EmployeeSearchResult>>;

  abstract getEmployeeDetails(id: number): Observable<ApiResultOf<EmployeeDetails>>;
  abstract updateEmployeeProfile(request: UpdateEmployeeProfileRequest): Observable<void>;
  abstract getEmployeeServices(id: number): Observable<ApiResultOf<EmployeeServices>>;
  abstract getServiceEmployees(serviceId: number): Observable<ApiResultOf<ServiceEmployees>>;

  abstract assignServiceEmployees(
    request: AssignServiceEmployeesRequest,
  ): Observable<AssignServiceEmployeesResponse>;

  abstract assignEmployeeToService(request: AssignEmployeeToServiceRequest): Observable<void>;
  abstract removeEmployeeFromService(serviceId: number, employeeId: number): Observable<void>;
  abstract addEmployeeSkills(request: AddEmployeeSkillsRequest): Observable<void>;
  abstract deleteEmployeeSkills(request: DeleteEmployeeSkillsRequest): Observable<void>;
  abstract addEmployeeCertifications(request: AddEmployeeCertificationsRequest): Observable<void>;
  abstract deleteEmployeeCertifications(
    request: DeleteEmployeeCertificationsRequest,
  ): Observable<void>;
}
