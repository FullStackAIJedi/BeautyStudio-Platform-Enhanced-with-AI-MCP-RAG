import {
  ApplicationConfig,
  inject,
  provideAppInitializer,
  provideBrowserGlobalErrorListeners,
} from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

import { routes } from './app.routes';

import { STORAGE_PORT } from './core/local-storage/storage.port';
import { LocalStorageAdapter } from './core/local-storage/local-storage.adapter';

import { IdentityRepository } from './domains/identity/application/interfaces/identity.repository';

import { CurrentUserProvider } from './domains/identity/application/ports/current-user.port';
import { AUTH_SESSION_PORT } from './domains/identity/application/ports/auth-session.port';

import { IdentityRepositoryImpl } from './domains/identity/infrastructure/repositories/IdentityRepositoryImpl';
import { LocalAuthSessionAdapter } from './domains/identity/infrastructure/repositories/local-auth-session.adapter';
import { AuthStore } from './domains/identity/presentation/stores/auth.store';

import { UserManagementRepository } from './domains/salon/application/ports/user-management-repository.port';
import { UserManagementApiRepository } from './domains/salon/infrastructure/repositories/user-management-api.repository';
import { EmployeeManagementRepository } from './domains/salon/application/ports/employee-management-repository.port';
import { EmployeeManagementApiRepository } from './domains/salon/infrastructure/repositories/employee-management-api.repository';
import { RoleRepository } from './domains/identity/application/ports/role-repository.port';
import { RoleRepositoryImpl } from './domains/identity/infrastructure/repositories/role.repository.impl';
import { SkillManagementRepository } from './domains/salon/application/ports/skill-мanagement-repository.port';
import { SkillManagementApiRepository } from './domains/salon/infrastructure/repositories/skill-management-api.repository';
import { CertificationManagementRepository } from './domains/salon/application/ports/certification-management-repository.port';
import { CertificationManagementApiRepository } from './domains/salon/infrastructure/repositories/certification-management-api.repository';
import { PortfolioManagementRepository } from './domains/salon/application/ports/portfolio-management-repository.port';
import { PortfolioManagementApiRepository } from './domains/salon/infrastructure/repositories/portfolio-management-api.repository';
import { ServiceManagementRepository } from './domains/salon/application/ports/service-management-repository.port';
import { ServiceManagementApiRepository } from './domains/salon/infrastructure/repositories/service-management-api.repository';
import { CategoryManagementRepository } from './domains/salon/application/ports/category-management-repository.port';
import { CategoryManagementApiRepository } from './domains/salon/infrastructure/repositories/category-management-api.repository';
import { LocationManagementRepository } from './domains/salon/application/ports/location-management.repository';
import { LocationManagementApiRepository } from './domains/salon/infrastructure/repositories/location-management-api.repository';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideHttpClient(),

    { provide: STORAGE_PORT, useClass: LocalStorageAdapter },

    { provide: IdentityRepository, useExisting: IdentityRepository },
    { provide: IdentityRepository, useClass: IdentityRepositoryImpl },
    { provide: AUTH_SESSION_PORT, useClass: LocalAuthSessionAdapter },
    { provide: CurrentUserProvider, useExisting: AuthStore },
    { provide: STORAGE_PORT, useClass: LocalStorageAdapter },
    { provide: UserManagementRepository, useClass: UserManagementApiRepository },
    { provide: EmployeeManagementRepository, useClass: EmployeeManagementApiRepository },
    { provide: RoleRepository, useClass: RoleRepositoryImpl },

    provideAppInitializer(() => {
      const auth = inject(AuthStore);
      return firstValueFrom(auth.initialize());
    }),
    { provide: SkillManagementRepository, useClass: SkillManagementApiRepository },
    { provide: CertificationManagementRepository, useClass: CertificationManagementApiRepository },
    {
      provide: PortfolioManagementRepository,
      useClass: PortfolioManagementApiRepository,
    },
    {
      provide: ServiceManagementRepository,
      useClass: ServiceManagementApiRepository,
    },
    {
      provide: CategoryManagementRepository,
      useClass: CategoryManagementApiRepository,
    },
    {
      provide: LocationManagementRepository,
      useClass: LocationManagementApiRepository,
    },
  ],
};
