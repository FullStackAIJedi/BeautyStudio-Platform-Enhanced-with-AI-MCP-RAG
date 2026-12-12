import { NavigationItem } from './navigation.model';

export const NAVIGATION_ITEMS: NavigationItem[] = [
  { label: 'Dashboard', icon: 'layout-dashboard', route: '/dashboard', minRole: 'Stylist' },
  {
    label: 'Identity',
    icon: 'users',
    children: [
      {
        label: 'Employees',
        description: 'Manage application employees',
        icon: 'user-round',
        route: '/identity/employees',
        minRole: 'Salon Manager',
      },
      {
        label: 'Users',
        description: 'Manage application users',
        icon: 'user-round',
        route: '/identity/users',
        minRole: 'Salon Manager',
      },
      {
        label: 'Roles',
        description: 'Manage user roles and permissions',
        icon: 'shield-check',
        route: '/identity/roles',
        minRole: 'Salon Manager',
      },
    ],
  },
  {
    label: 'Appointments',
    icon: 'calendar-days',
    minRole: 'Stylist',
    children: [
      {
        label: 'All Appointments',
        description: 'View and manage appointments',
        icon: 'calendar',
        route: '/appointments',
      },
      {
        label: 'Calendar',
        description: 'View appointments calendar',
        icon: 'calendar-clock',
        route: '/appointments/calendar',
      },
    ],
  },
  {
    label: 'Services',
    icon: 'scissors',
    minRole: 'Stylist',
    children: [
      {
        label: 'All Services',
        description: 'Manage studio services',
        icon: 'list',
        route: '/services',
      },
      {
        label: 'Categories',
        description: 'Manage service categories',
        icon: 'folders',
        route: '/services/categories',
      },
    ],
  },
  {
    label: 'Products',
    icon: 'package',
    minRole: 'Stylist',
    children: [
      {
        label: 'All Products',
        description: 'Manage products',
        icon: 'package',
        route: '/products',
      },
      {
        label: 'Inventory',
        description: 'Track product stock',
        icon: 'boxes',
        route: '/products/inventory',
      },
    ],
  },
  {
    label: 'Staff',
    icon: 'contact-round',
    minRole: 'Salon Manager',
    children: [
      {
        label: 'Employees',
        description: 'Manage studio employees',
        icon: 'users',
        route: '/staff',
      },
      {
        label: 'Schedules',
        description: 'Manage working schedules',
        icon: 'clock',
        route: '/staff/schedules',
      },
    ],
  },
  {
    label: 'Reports',
    icon: 'chart-no-axes-combined',
    route: '/reports',
    minRole: 'Salon Director',
  },
  { label: 'Settings', icon: 'settings', route: '/settings', roles: ['Boss', 'Salon Director'] },
];
