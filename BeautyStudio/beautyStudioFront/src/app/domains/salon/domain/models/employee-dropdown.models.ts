export interface EmployeeDropdownDto {
  employeeId: number;
  firstName: string;
  lastName: string;
  avatarUrl: string | null;
}

export interface EmployeeDropdownRequest {
  page: number;
  pageSize: number;
  firstName?: string;
  lastName?: string;
}
