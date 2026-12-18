export interface EmployeeOutputDto {
  id: number;
  userId: number;
  firstName: string;
  lastName: string;
  userName: string;
  email: string;
  phoneNumber: string;
  roleId: number;
  locationId: number | null;
  bio: string | null;
  profilePhotoUrl: string | null;
  experienceYears: number;
  employmentStatus: number;
  canReceiveAppointments: boolean;
  isVisibleInBooking: boolean;
  points: number;
}
