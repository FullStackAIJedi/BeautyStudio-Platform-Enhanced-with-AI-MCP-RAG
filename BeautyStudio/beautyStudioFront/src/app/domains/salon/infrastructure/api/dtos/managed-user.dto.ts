export interface ManagedUsersResponseDto {
  users: ManagedUserDto[];
  page: number;
  totalPages: number;
}

export interface ManagedUserDto {
  id: number;
  email: string;
  userName: string;
  firstName: string;
  lastName: string;
  avatar: string;
  phoneNumber: string;
  isActive: boolean;
  isBlocked: boolean;
  emailVerified: boolean;
  phoneVerified: boolean;
  createdAt: string;
  lastLoginAt: string | null;
  roleName: string | null;
  roleLevel: number;
}
