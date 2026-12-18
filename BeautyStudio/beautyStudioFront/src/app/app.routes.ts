import { Routes } from '@angular/router';

import { MainLayoutComponent } from '../app/core/layout/main-layout/main-layout.component';
import { authGuard } from '../app/core/auth/auth.guard';
import { guestGuard } from '../app/core/auth/guest.guard';
import { roleGuard } from '../app/core/auth/role.guard';
import { BerryLayoutComponent } from './core/layout/berry-layout/berry-layout.component';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./domains/identity/presentation/pages/login/login.component').then(
        (m) => m.LoginComponent,
      ),
  },
  {
    path: 'register-client',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./domains/identity/presentation/pages/register-client/register-client.component').then(
        (m) => m.RegisterClientComponent,
      ),
  },
  {
    path: 'register-employee',
    canActivate: [authGuard, roleGuard({ roles: ['Boss'] })],
    loadComponent: () =>
      import('./domains/identity/presentation/pages/register-employee/register-employee.component').then(
        (m) => m.RegisterEmployeeComponent,
      ),
  },
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard],
    children: [
      { path: '', redirectTo: 'profile', pathMatch: 'full' },
      {
        path: 'profile',
        loadComponent: () =>
          import('./domains/identity/presentation/pages/profile/profile.component').then(
            (m) => m.ProfileComponent,
          ),
      },
      {
        path: 'profile/:id',
        loadComponent: () =>
          import('./domains/identity/presentation/pages/profile/profile.component').then(
            (m) => m.ProfileComponent,
          ),
      },
      {
        path: 'roles/:id',
        loadComponent: () =>
          import('./domains/salon/presentation/pages/role-management/role-management.component').then(
            (m) => m.RoleManagementComponent,
          ),
      },
      {
        path: 'skills/:id',
        loadComponent: () =>
          import('./domains/salon/presentation/pages/skills/skills.component').then(
            (m) => m.SkillsComponent,
          ),
      },
      {
        path: 'schedule',
        loadComponent: () =>
          import('./domains/salon/presentation/pages/schedule/schedule.component').then(
            (m) => m.ScheduleComponent,
          ),
      },
      {
        path: 'schedule/:id',
        loadComponent: () =>
          import('./domains/salon/presentation/pages/schedule/schedule.component').then(
            (m) => m.ScheduleComponent,
          ),
      },
      {
        path: 'portfolio',
        loadComponent: () =>
          import('./domains/salon/presentation/pages/portfolio/portfolio.component').then(
            (m) => m.PortfolioComponent,
          ),
      },
      {
        path: 'portfolio/:id',
        loadComponent: () =>
          import('./domains/salon/presentation/pages/portfolio/portfolio.component').then(
            (m) => m.PortfolioComponent,
          ),
      },
      {
        path: 'certificates/:id',
        loadComponent: () =>
          import('./domains/salon/presentation/pages/certificates/certificates.component').then(
            (m) => m.CertificatesComponent,
          ),
      },
      {
        path: 'dashboard',
        component: BerryLayoutComponent,
        canActivate: [authGuard, roleGuard({ minRole: 'Stylist' })],
        children: [
          {
            path: '',
            loadComponent: () =>
              import('./domains/salon/presentation/pages/dashboard/dashboard.component').then(
                (m) => m.DashboardComponent,
              ),
          },
          {
            path: 'management/employees',
            canActivate: [roleGuard({ minRole: 'Salon Manager' })],
            loadComponent: () =>
              import('./domains/salon/presentation/pages/employee-management/employee-management.component').then(
                (m) => m.EmployeeManagementComponent,
              ),
          },
          {
            path: 'management/certificates',
            canActivate: [roleGuard({ minRole: 'Salon Manager' })],
            loadComponent: () =>
              import('./domains/salon/presentation/pages/certificate-management/certification-management.component').then(
                (m) => m.CertificationManagementComponent,
              ),
          },
          {
            path: 'management/skills',
            canActivate: [roleGuard({ minRole: 'Salon Manager' })],
            loadComponent: () =>
              import('./domains/salon/presentation/pages/skill-management/skill-management.component').then(
                (m) => m.SkillManagementComponent,
              ),
          },
          {
            path: 'management/roles',
            canActivate: [roleGuard({ minRole: 'Salon Manager' })],
            loadComponent: () =>
              import('./domains/salon/presentation/pages/role-management/role-management.component').then(
                (m) => m.RoleManagementComponent,
              ),
          },
          {
            path: 'management/users',
            canActivate: [roleGuard({ minRole: 'Salon Manager' })],
            loadComponent: () =>
              import('./domains/salon/presentation/pages/user-management/user-management.component').then(
                (m) => m.UserManagementComponent,
              ),
          },
          {
            path: 'management/services',
            canActivate: [roleGuard({ minRole: 'Salon Manager' })],
            loadComponent: () =>
              import('./domains/salon/presentation/pages/service-management/service-management.component').then(
                (m) => m.ServiceManagementComponent,
              ),
          },
          {
            path: 'management/locations',
            canActivate: [roleGuard({ minRole: 'Salon Manager' })],
            loadComponent: () =>
              import('./domains/salon/presentation/pages/location-management/location-management.component').then(
                (m) => m.LocationManagementComponent,
              ),
          },
          {
            path: 'management/categories',
            canActivate: [roleGuard({ minRole: 'Salon Manager' })],
            loadComponent: () =>
              import('./domains/salon/presentation/pages/category-management/category-management.component').then(
                (m) => m.CategoryManagementComponent,
              ),
          },
        ],
      },
    ],
  },
  { path: '**', redirectTo: 'login' },
];
