export interface Skill {
  id: number;
  employeeId: number;
  skillName: string;
  skillLevel: number;
  verifiedByEmployeeId: number | null;
  verifiedAt: string | null;
}

export interface SkillPaginationRequest {
  page: number;
  pageSize: number;
  search?: string;
}

export interface CreateSkillRequest {
  employeeId: number;
  skillName: string;
  skillLevel: number;
}

export interface EditSkillRequest {
  id: number;
  employeeId: number;
  skillName: string;
  skillLevel: number;
  verifiedByEmployeeId?: number | null;
  verifiedAt?: string | null;
}

export interface DeleteSkillRequest {
  employeeId: number;
  skillIds: number[];
}
