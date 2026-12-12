import { Role } from './role.model';

export interface UserRole {
  userId: number;
  roleId: number;
  role?: Role;
}
