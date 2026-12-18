export interface RegisterEmployeeRequestDto {
  firstName: string;
  lastName: string;
  locationId: number;
  userName: string;
  email: string;
  password: string;
  confirmPassword: string;
  phoneNumber: string;
  roleId: number;
  avatar: string;
}
