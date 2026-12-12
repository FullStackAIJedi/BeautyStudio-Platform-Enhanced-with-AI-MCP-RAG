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

export interface CreateRoleRequest {
  name: string;
  description?: string | null;
}

export interface EditRoleRequest {
  id: number;
  name: string;
  description?: string | null;
}

export interface RolePaginationRequest {
  page: number;
  pageSize: number;
  search?: string;
}
