import { RoleName } from '../../../domains/identity/domain/models/role.model';

export interface NavigationChild {
  label: string;
  description?: string;
  icon: string;
  route: string;
  minRole?: RoleName;
  roles?: RoleName[];
}

export interface NavigationItem {
  label: string;
  icon: string;
  route?: string;
  minRole?: RoleName;
  roles?: RoleName[];
  children?: NavigationChild[];
}
