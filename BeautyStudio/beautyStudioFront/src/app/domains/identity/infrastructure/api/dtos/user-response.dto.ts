export interface UserResponseDto {
  userId: string;
  email: string;
  avatar: string;
  firstName: string;
  lastName: string;

  userName: string;
  phoneNumber: string;
  createdAt: string;
  updatedAt: string;
  lastLoginAt: string;

  isActive: boolean;
  isBlocked: boolean;
  emailVerified: boolean;
  phoneVerified: boolean;

  roles: string[];
}
