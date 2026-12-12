import { UserRole } from '../models/user-role.model';

export interface User {
  id: number;

  email: string;
  avatar: string;
  userName: string;
  firstName: string;
  lastName: string;
  phoneNumber: string;

  createdAt: string;
  updatedAt: string | null;
  lastLoginAt: string | null;

  isActive: boolean;
  isBlocked: boolean;
  emailVerified: boolean;
  phoneVerified: boolean;

  roles: UserRole[];
}
