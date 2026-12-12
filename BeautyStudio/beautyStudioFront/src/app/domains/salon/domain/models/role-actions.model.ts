export interface VerifyEmailRequest {
  userId: number;
}

export interface VerifyPhoneRequest {
  userId: number;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}

export interface RemoveRoleRequestV2 {
  userId: number;
  roleId: number;
}
