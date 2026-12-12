import {
  AddEmployeeCertificationsRequest,
  AddEmployeeSkillsRequest,
  AssignEmployeeToServiceRequest,
  AssignServiceEmployeesRequest,
  DeleteEmployeeCertificationsRequest,
  DeleteEmployeeSkillsRequest,
  SearchEmployeesRequest,
  UpdateEmployeeProfileRequest,
} from '../../../domain/models/employee-management.model';

export type SearchEmployeesQueryDto = SearchEmployeesRequest;
export type UpdateEmployeeProfileCommandDto = UpdateEmployeeProfileRequest;
export type AssignServiceEmployeesCommandDto = AssignServiceEmployeesRequest;
export type AssignEmployeeToServiceCommandDto = AssignEmployeeToServiceRequest;
export type AddEmployeeSkillsCommandDto = AddEmployeeSkillsRequest;
export type DeleteEmployeeSkillsCommandDto = DeleteEmployeeSkillsRequest;
export type AddEmployeeCertificationsCommandDto = AddEmployeeCertificationsRequest;
export type DeleteEmployeeCertificationsCommandDto = DeleteEmployeeCertificationsRequest;
