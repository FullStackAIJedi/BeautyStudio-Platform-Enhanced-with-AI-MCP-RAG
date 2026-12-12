export interface LoginResponseDto {
  data: {
    userId: number;
    roleName: string;
    roleLevel: number;

    userName: string;
    firstName: string;
    lastName: string;
    email: string;
    phoneNumber: string;

    createdAt: string;
    lastLoginAt?: string;

    isActive: boolean;
    isBlocked: boolean;
  };
}
