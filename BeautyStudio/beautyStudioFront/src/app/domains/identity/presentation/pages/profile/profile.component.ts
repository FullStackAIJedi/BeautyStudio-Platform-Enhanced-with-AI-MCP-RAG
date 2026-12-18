import { Component, inject, computed, signal, effect } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { EmployeeManagementStore } from 'src/app/domains/salon/presentation/stores/employee-management.store';
import { MOCK_EMPLOYEE_SERVICES } from './employee-services.mock';

import { ButtonComponent, ButtonConfig } from 'src/app/shared/ui/button/button.component';
import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';

import {
  AddEmployeeCertificationsRequest,
  AddEmployeeSkillsRequest,
  DeleteEmployeeCertificationsRequest,
  DeleteEmployeeSkillsRequest,
} from 'src/app/domains/salon/domain/models/employee-management.model';

import { UpperCasePipe } from '@angular/common';
import { ROLES } from 'src/app/shared/roles/role.constants';
import { STORAGE_PORT } from 'src/app/core/local-storage/storage.port';
import { PortfolioManagementStore } from 'src/app/domains/salon/presentation/stores/portfolio-management.store';
import { CreatePortfolioItemRequest } from 'src/app/domains/salon/domain/models/portfolio-management.model';

type ModalType =
  | 'addSkills'
  | 'deleteSkills'
  | 'addCertification'
  | 'deleteCertification'
  | 'services'
  | 'editProfile'
  | 'addPortfolio'
  | null;

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [FormsModule, ButtonComponent, ModalComponent, UpperCasePipe, RouterLink],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss',
})
export class ProfileComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly storage = inject(STORAGE_PORT);

  readonly portfolioStore = inject(PortfolioManagementStore);
  readonly employeeStore = inject(EmployeeManagementStore);

  private readonly currentUserIdKey = 'auth.currentUserId';
  private readonly currentEmployeeIdKey = 'employee.currentId';

  private getStoredId(key: string): number | null {
    const id = this.storage.get<number>(key);
    return id !== null && Number.isInteger(Number(id)) && Number(id) > 0 ? Number(id) : null;
  }

  readonly currentUserId = computed(() => this.getStoredId(this.currentUserIdKey));
  readonly employeeId = computed(() => this.getStoredId(this.currentEmployeeIdKey));
  private readonly routeParams = toSignal(this.route.paramMap, {
    initialValue: this.route.snapshot.paramMap,
  });

  readonly expandedCategory = signal<number | null>(null);
  readonly employeeServices = computed(() => {
    return this.employeeStore.employeeServices();
  });

  readonly categories = computed(() => {
    const services = this.employeeServices() ?? [];

    const grouped = new Map<
      number,
      {
        categoryId: number;
        categoryName: string;
        categoryDescription: string;
        services: NonNullable<typeof services>;
      }
    >();

    for (const service of services) {
      let category = grouped.get(service.categoryId);

      if (!category) {
        category = {
          categoryId: service.categoryId,
          categoryName: service.categoryName,
          categoryDescription: service.categoryDescription,
          services: [],
        };

        grouped.set(service.categoryId, category);
      }

      category.services.push(service);
    }

    return Array.from(grouped.values());
  });

  readonly leftCategories = computed(() => this.categories().filter((_, index) => index % 2 === 0));
  readonly rightCategories = computed(() =>
    this.categories().filter((_, index) => index % 2 !== 0),
  );

  readonly activeModal = signal<ModalType>(null);
  readonly modalConfig: ModalConfig = {
    size: 'sm',
    closeOnBackdrop: true,
    showCloseButton: true,
  };

  readonly actionButtonConfig: ButtonConfig = {
    variant: 'solid',
    size: 'md',
    shape: 'rectangle',
    borderRadius: '1.5rem',
    height: '52px',
    background: '#392c47',
    color: '#ffffff',
    fontSize: '1.2rem',
    fontWeight: 800,
    transition: 'all 0.2s ease',
  };

  galleryModalConfig: ModalConfig = {
    size: 'xl',
    background: 'transparent',
    color: '#fff',
    padding: '0',
    borderRadius: '0',
    maxWidth: '100vw',
    maxHeight: '100vh',
    closeOnBackdrop: true,
    showCloseButton: true,
    customClass: 'portfolio-gallery-modal',
  };

  readonly targetUserId = computed(() => {
    const routeUserId = this.routeParams().get('id');

    if (routeUserId !== null) {
      const parsedUserId = Number(routeUserId);
      return Number.isInteger(parsedUserId) && parsedUserId > 0 ? parsedUserId : null;
    }
    return this.currentUserId();
  });

  constructor() {
    effect(() => {
      const userId = this.targetUserId();

      if (userId === null) return;
      this.employeeStore.loadEmployeeDetails(userId, () => {
        const employee = this.employeeStore.selectedEmployee();

        if (!employee || employee.userId !== userId) return;
        this.employeeStore.loadEmployeeServices(userId);
      });
    });
  }

  readonly currentEmployee = computed(() => {
    const targetUserId = this.targetUserId();
    const employee = this.employeeStore.selectedEmployee();
    if (targetUserId === null || !employee || employee.userId !== targetUserId) {
      return null;
    }

    return employee;
  });

  readonly isOwnProfile = computed(() => {
    const currentUserId = this.currentUserId();
    const targetUserId = this.targetUserId();

    return currentUserId !== null && targetUserId !== null && currentUserId === targetUserId;
  });

  readonly employeeRoleName = computed(
    () => ROLES.find((role) => role.id === this.currentEmployee()?.roleId)?.name ?? 'Unknown',
  );

  get modalTitle(): string {
    const titles: Record<Exclude<ModalType, null>, string> = {
      addSkills: 'Add skills',
      deleteSkills: 'Delete skills',
      addCertification: 'Add certification',
      deleteCertification: 'Delete certifications',
      services: 'Manage services',
      editProfile: 'Edit Employee Profile',
      addPortfolio: 'Add portfolio item',
    };

    const modal = this.activeModal();

    return modal ? titles[modal] : '';
  }

  private getCurrentEmployeeId(): number | null {
    if (!this.isOwnProfile()) {
      return null;
    }

    return this.employeeId();
  }

  openAddSkillsModal(): void {
    if (!this.isOwnProfile()) return;

    this.activeModal.set('addSkills');
  }

  openDeleteSkillsModal(): void {
    if (!this.isOwnProfile()) return;

    this.activeModal.set('deleteSkills');
  }

  openAddCertificationModal(): void {
    if (!this.isOwnProfile()) return;

    this.activeModal.set('addCertification');
  }

  openDeleteCertificationModal(): void {
    if (!this.isOwnProfile()) return;

    this.activeModal.set('deleteCertification');
  }

  openEditProfileModal(): void {
    if (!this.isOwnProfile()) return;

    const employee = this.currentEmployee();
    if (!employee || this.getCurrentEmployeeId() === null) return;

    this.editBio = employee.bio ?? '';
    this.email = employee.email ?? '';
    this.userName = employee.userName ?? '';
    this.phoneNumber = employee.phoneNumber ?? '';
    this.editProfilePhotoUrl = employee.profilePhotoUrl ?? '';
    this.editExperienceYears = employee.experienceYears;
    this.editEmploymentStatus = employee.employmentStatus === 1;
    this.editCanReceiveAppointments = employee.canReceiveAppointments;
    this.editIsVisibleInBooking = employee.isVisibleInBooking;

    this.activeModal.set('editProfile');
  }

  openAddPortfolioModal(): void {
    if (!this.isOwnProfile()) return;

    this.activeModal.set('addPortfolio');
  }

  closeModal(): void {
    this.activeModal.set(null);
  }

  skillName = '';
  skillLevel = 1;
  skillIdsInput = '';

  email = '';
  userName = '';
  phoneNumber = '';

  firstName = '';
  lastName = '';
  certificationTitle = '';
  certificationIssuer = '';
  certificateNumber = '';
  issuedAt = '';
  expiresAt = '';
  documentUrl = '';

  certificationIdsInput = '';

  editBio = '';
  editProfilePhotoUrl = '';
  editExperienceYears = 0;
  editEmploymentStatus = true;
  editCanReceiveAppointments = true;
  editIsVisibleInBooking = true;

  portfolioTitle = '';
  portfolioDescription = '';
  portfolioServiceId: number | null = null;
  portfolioLocationId: number | null = null;

  portfolioImageUrl1 = '';
  portfolioImageUrl2 = '';
  portfolioImageUrl3 = '';
  portfolioImageUrl4 = '';
  portfolioImageUrl5 = '';
  portfolioImageUrl6 = '';

  portfolioServiceDate = '';
  portfolioTagIdsInput = '';

  addEmployeeSkills(
    request: Omit<AddEmployeeSkillsRequest, 'employeeId'>,
    onSuccess?: () => void,
  ): void {
    const employeeId = this.getCurrentEmployeeId();

    if (employeeId === null) return;

    this.employeeStore.addEmployeeSkills({ ...request, employeeId }, onSuccess);
  }

  submitAddSkills(): void {
    if (!this.isOwnProfile() || !this.skillName.trim()) return;

    const employeeId = this.getCurrentEmployeeId();

    if (employeeId === null) return;

    const request: AddEmployeeSkillsRequest = {
      employeeId,
      skillName: this.skillName.trim(),
      skillLevel: Number(this.skillLevel),
    };

    this.employeeStore.addEmployeeSkills(request, () => {
      this.skillName = '';
      this.skillLevel = 1;

      this.closeModal();

      this.employeeStore.loadEmployeeDetails(employeeId);
    });
  }

  deleteEmployeeSkills(
    request: Omit<DeleteEmployeeSkillsRequest, 'employeeId'>,
    onSuccess?: () => void,
  ): void {
    const employeeId = this.getCurrentEmployeeId();

    if (employeeId === null) return;

    this.employeeStore.deleteEmployeeSkills({ ...request, employeeId }, onSuccess);
  }

  submitDeleteSkills(): void {
    if (!this.isOwnProfile()) return;

    const skillIds = this.skillIdsInput
      .split(',')
      .map((id) => Number(id.trim()))
      .filter((id) => Number.isInteger(id) && id > 0);

    if (skillIds.length === 0) return;

    this.deleteEmployeeSkills({ skillIds }, () => {
      this.skillIdsInput = '';
      this.closeModal();
    });
  }

  addEmployeeCertifications(
    request: Omit<AddEmployeeCertificationsRequest, 'employeeId'>,
    onSuccess?: () => void,
  ): void {
    const employeeId = this.getCurrentEmployeeId();

    if (employeeId === null) return;

    this.employeeStore.addEmployeeCertifications({ ...request, employeeId }, onSuccess);
  }

  submitAddCertification(): void {
    if (!this.isOwnProfile() || !this.certificationTitle.trim()) {
      return;
    }

    this.addEmployeeCertifications(
      {
        title: this.certificationTitle.trim(),
        issuer: this.certificationIssuer.trim() || null,
        certificateNumber: this.certificateNumber.trim() || null,
        issuedAt: this.issuedAt || null,
        expiresAt: this.expiresAt || null,
        documentUrl: this.documentUrl.trim() || null,
      },
      () => {
        this.certificationTitle = '';
        this.certificationIssuer = '';
        this.certificateNumber = '';
        this.issuedAt = '';
        this.expiresAt = '';
        this.documentUrl = '';

        this.closeModal();
      },
    );
  }

  deleteEmployeeCertifications(
    request: Omit<DeleteEmployeeCertificationsRequest, 'employeeId'>,
    onSuccess?: () => void,
  ): void {
    const employeeId = this.getCurrentEmployeeId();

    if (employeeId === null) return;

    this.employeeStore.deleteEmployeeCertifications({ ...request, employeeId }, onSuccess);
  }

  submitDeleteCertification(): void {
    if (!this.isOwnProfile()) return;

    const certificationIds = this.certificationIdsInput
      .split(',')
      .map((id) => Number(id.trim()))
      .filter((id) => Number.isInteger(id) && id > 0);

    if (certificationIds.length === 0) return;

    this.deleteEmployeeCertifications({ certificationIds }, () => {
      this.certificationIdsInput = '';
      this.closeModal();
    });
  }

  submitEditProfile(): void {
    if (!this.isOwnProfile()) return;

    const employeeId = this.getCurrentEmployeeId();
    const userId = this.targetUserId();

    if (employeeId === null || userId === null) return;

    this.employeeStore.updateEmployeeProfile(
      {
        bio: this.editBio.trim() || null,
        email: this.email.trim() || null,
        userName: this.userName.trim() || null,
        phoneNumber: this.phoneNumber.trim() || null,
        profilePhotoUrl: this.editProfilePhotoUrl.trim() || null,
        experienceYears: this.editExperienceYears,
        employmentStatus: this.editEmploymentStatus ? 1 : 0,
        canReceiveAppointments: this.editCanReceiveAppointments,
        isVisibleInBooking: this.editIsVisibleInBooking,
      },
      () => {
        this.closeModal();
        this.employeeStore.loadEmployeeDetails(userId);
      },
    );
  }

  addPortfolioItem(
    request: Omit<CreatePortfolioItemRequest, 'employeeId'>,
    onSuccess?: () => void,
  ): void {
    const employeeId = this.getCurrentEmployeeId();

    if (employeeId === null) return;

    this.portfolioStore.createPortfolioItem(
      {
        ...request,
        employeeId,
      },
      employeeId,
      onSuccess,
    );
  }

  submitAddPortfolioItem(): void {
    if (
      !this.isOwnProfile() ||
      !this.portfolioTitle.trim() ||
      !this.portfolioDescription.trim() ||
      this.portfolioLocationId === null ||
      this.portfolioLocationId <= 0 ||
      !this.portfolioImageUrl1.trim() ||
      !this.portfolioServiceDate
    ) {
      return;
    }

    const tagIds = this.portfolioTagIdsInput
      .split(',')
      .map((id) => Number(id.trim()))
      .filter((id) => Number.isInteger(id) && id > 0);

    this.addPortfolioItem(
      {
        serviceId: this.portfolioServiceId,
        title: this.portfolioTitle.trim(),
        description: this.portfolioDescription.trim(),
        locationId: this.portfolioLocationId,

        imageUrl1: this.portfolioImageUrl1.trim(),
        imageUrl2: this.portfolioImageUrl2.trim() || null,
        imageUrl3: this.portfolioImageUrl3.trim() || null,
        imageUrl4: this.portfolioImageUrl4.trim() || null,
        imageUrl5: this.portfolioImageUrl5.trim() || null,
        imageUrl6: this.portfolioImageUrl6.trim() || null,

        serviceDate: this.portfolioServiceDate,
        tagIds,
      },
      () => {
        this.resetPortfolioForm();
        this.closeModal();
      },
    );
  }

  private resetPortfolioForm(): void {
    this.portfolioTitle = '';
    this.portfolioDescription = '';
    this.portfolioServiceId = null;
    this.portfolioLocationId = null;

    this.portfolioImageUrl1 = '';
    this.portfolioImageUrl2 = '';
    this.portfolioImageUrl3 = '';
    this.portfolioImageUrl4 = '';
    this.portfolioImageUrl5 = '';
    this.portfolioImageUrl6 = '';

    this.portfolioServiceDate = '';
    this.portfolioTagIdsInput = '';
  }

  toggleCategory(categoryId: number): void {
    this.expandedCategory.update((current) => (current === categoryId ? null : categoryId));
  }

  isExpanded(categoryId: number): boolean {
    return this.expandedCategory() === categoryId;
  }
}
