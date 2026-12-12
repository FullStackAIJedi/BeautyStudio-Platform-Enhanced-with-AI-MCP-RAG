export interface SkillDto {
  id: number;
  employeeId: number;
  skillName: string;
  firstName: string;
  lastName: string;
  skillLevel: number;
  verifiedByEmployeeId: number | null;
  verifiedAt: string | null;
}

export interface CreateSkillRequestDto {
  employeeId: number;
  skillName: string;
  skillLevel: number;
}

export interface EditSkillRequestDto {
  id: number;
  employeeId: number;
  skillName: string;
  skillLevel: number;
  verifiedByEmployeeId?: number | null;
  verifiedAt?: string | null;
}

export interface DeleteSkillRequestDto {
  employeeId: number;
  skillIds: number[];
}

export interface EmployeeSkillDto {
  id: number;
  employeeId: number;
  skillName: string;
  skillLevel: number;
  verifiedByEmployeeId: number | null;
  verifiedAt: string | null;
}

export interface PaginatedEmployeeSkillsDto {
  data: EmployeeSkillDto[];
  page: number;
  pageSize: number;
  hasNextPage: boolean;
}
