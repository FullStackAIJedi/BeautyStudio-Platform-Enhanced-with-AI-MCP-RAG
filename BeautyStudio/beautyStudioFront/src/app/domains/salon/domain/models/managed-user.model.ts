export type UserRole = 'Boss' | 'Salon Director' | 'Salon Manager' | 'Stylist' | 'Client';
export type LiteralRoleName = Exclude<RoleName, string>;

export const ROLE_IDS: Record<LiteralRoleName, number> = {
  Client: 1,
  'Junior Assistant': 2,
  'Junior Stylist': 3,
  Stylist: 4,
  'Senior Stylist': 5,
  'Top Stylist': 6,
  'Head Stylist': 7,
  'Salon Manager': 8,
  'Salon Director': 9,
  Boss: 10,
};

export const ROLE_BY_ID: Record<number, RoleName> = {
  1: 'Client',
  2: 'Junior Assistant',
  3: 'Junior Stylist',
  4: 'Stylist',
  5: 'Senior Stylist',
  6: 'Top Stylist',
  7: 'Head Stylist',
  8: 'Salon Manager',
  9: 'Salon Director',
  10: 'Boss',
};

export type RoleName =
  | 'Client'
  | 'Junior Assistant'
  | 'Junior Stylist'
  | 'Stylist'
  | 'Senior Stylist'
  | 'Top Stylist'
  | 'Head Stylist'
  | 'Salon Manager'
  | 'Salon Director'
  | 'Boss'
  | (string & {});

export const ROLE_LEVELS: Record<RoleName, number> = {
  Client: 1,
  'Junior Assistant': 2,
  'Junior Stylist': 3,
  Stylist: 4,
  'Senior Stylist': 5,
  'Top Stylist': 6,
  'Head Stylist': 7,
  'Salon Manager': 8,
  'Salon Director': 9,
  Boss: 10,
} as const;

export interface Role {
  id: number;
  name: RoleName;
  roleLevel: number;
  description: string | null;
}

export interface ManagedUser {
  id: number; // Employee.Id - Entity<int>
  userId: number; // Employee.UserId -> Identity User
  firstName: string;
  lastName: string;
  fullName: string;
  roleId: number; // Employee.RoleId 1-10
  roles: UserRole[]; // производно от roleId, за да работи като в Identity
  locationId: number;
  bio: string | null;
  profilePhotoUrl: string | null;
  experienceYears: number;
  employmentStatus: number;
  canReceiveAppointments: boolean;
  isVisibleInBooking: boolean;
  points: number;
  email?: string; // идва от Identity, ако backend-а го връща в същия DTO
  isActive: boolean;
  createdAt: string;
}

export interface AssignRoleRequest {
  userId: number;
  roleId: number;
}

export interface RemoveRoleRequest {
  userId: number;
  roleId: number;
}

export interface RegisterEmployeeRequest {
  email: string;
  userName: string;
  firstName: string;
  lastName: string;
  password: string;
  phoneNumber: string;
  roleId: number;
  avatar: string;
}
