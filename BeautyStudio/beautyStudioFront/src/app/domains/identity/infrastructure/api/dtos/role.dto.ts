export interface RoleDto {
  id: number;
  name: string;
  description: string | null;
}

export interface CreateRoleRequestDto {
  name: string;
  description: string | null;
}

export interface EditRoleRequestDto {
  id: number;
  name: string;
  description: string | null;
}
