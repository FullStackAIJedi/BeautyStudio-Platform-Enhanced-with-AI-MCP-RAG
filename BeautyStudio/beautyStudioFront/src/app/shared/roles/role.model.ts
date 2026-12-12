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
  | 'Boss';

export interface RoleOption {
  id: number;
  name: RoleName;
  level: number;
}
