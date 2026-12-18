export interface NavigationItem {
  id: string;
  title: string;
  type: 'item' | 'collapse' | 'group';
  translate?: string;
  icon?: string;
  hidden?: boolean;
  url?: string;
  classes?: string;
  external?: boolean;
  target?: boolean;
  breadcrumbs?: boolean;
  children?: NavigationItem[];
  role?: string[];
  isMainParent?: boolean;
}

export const NavigationItems: NavigationItem[] = [
  {
    id: 'back',
    title: 'Profile',
    type: 'group',
    icon: 'icon-navigation',
    children: [
      {
        id: 'profile-page',
        title: 'Profile page',
        type: 'item',
        classes: 'nav-item',
        url: '/profile',
        icon: 'ti ti-user',
        breadcrumbs: false,
      },
      {
        id: 'profile-page',
        title: 'Boss messages',
        type: 'item',
        classes: 'nav-item',
        url: '/profile',
        icon: 'ti ti-user',
        breadcrumbs: false,
      },
    ],
  },
  {
    id: 'employee-management',
    title: 'Employee Management',
    type: 'group',
    icon: 'icon-navigation',
    children: [
      {
        id: 'employees',
        title: 'Employees',
        type: 'item',
        classes: 'nav-item',
        url: '/dashboard/management/employees',
        icon: 'ti ti-user',
        breadcrumbs: false,
      },
      {
        id: 'roles',
        title: 'Roles',
        type: 'item',
        classes: 'nav-item',
        url: '/dashboard/management/roles',
        icon: 'ti ti-user',
        breadcrumbs: false,
      },
      {
        id: 'certificates',
        title: 'Certificates',
        type: 'item',
        classes: 'nav-item',
        url: '/dashboard/management/certificates',
        icon: 'ti ti-user',
        breadcrumbs: false,
      },
      {
        id: 'skills',
        title: 'Skills',
        type: 'item',
        classes: 'nav-item',
        url: '/dashboard/management/skills',
        icon: 'ti ti-user',
        breadcrumbs: false,
      },
    ],
  },
  {
    id: 'user-management',
    title: 'User Management',
    type: 'group',
    icon: 'icon-navigation',
    children: [
      {
        id: 'user-mnagement',
        title: 'Users',
        type: 'item',
        classes: 'nav-item',
        url: '/dashboard/management/users',
        icon: 'ti ti-user',
        breadcrumbs: false,
      },
    ],
  },
  {
    id: 'service-management',
    title: 'Service Management',
    type: 'group',
    icon: 'scissors',
    children: [
      {
        id: 'service-mnagement',
        title: 'Services',
        type: 'item',
        classes: 'nav-item',
        url: '/dashboard/management/services',
        icon: 'ti ti-user',
        breadcrumbs: false,
      },
      {
        id: 'location-mnagement',
        title: 'Locations',
        type: 'item',
        classes: 'nav-item',
        url: '/dashboard/management/locations',
        icon: 'ti ti-user',
        breadcrumbs: false,
      },
      {
        id: 'category-mnagement',
        title: 'Categories',
        type: 'item',
        classes: 'nav-item',
        url: '/dashboard/management/categories',
        icon: 'ti ti-user',
        breadcrumbs: false,
      },
    ],
  },
  {
    id: 'appointments',
    title: 'Schedule mnagement',
    type: 'group',
    icon: 'calendar-days',
    children: [
      {
        id: 'schedule-mnagement',
        title: 'Schedules',
        type: 'item',
        classes: 'nav-item',
        url: '/dashboard/management/schedule',
        icon: 'ti ti-user',
        breadcrumbs: false,
      },
    ],
  },
  {
    id: 'eshop',
    title: 'E-Shop',
    type: 'group',
    icon: 'package',
    children: [
      {
        id: 'product-mnagement',
        title: 'All Products',
        type: 'item',
        classes: 'nav-item',
        url: '/dashboard/management/products',
        icon: 'package',
        breadcrumbs: false,
      },
      {
        id: 'inventory-mnagement',
        title: 'Inventory',

        type: 'item',
        classes: 'nav-item',
        url: '/dashboard/management/inventory',
        icon: 'package',
        breadcrumbs: false,
      },
    ],
  },

  {
    id: 'other',
    title: 'Other',
    type: 'group',
    icon: 'icon-navigation',
    children: [
      {
        id: 'sample-page',
        title: 'Sample Page',
        type: 'item',
        url: '/sample-page',
        classes: 'nav-item',
        icon: 'ti ti-brand-chrome',
      },
    ],
  },
];
