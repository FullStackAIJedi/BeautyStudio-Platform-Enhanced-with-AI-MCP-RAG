import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged, finalize, Subject } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { ServiceManagementStore } from '../../stores/service-management.store';
import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';
import { ButtonComponent } from 'src/app/shared/ui/button/button.component';
import { PaginationComponent } from 'src/app/shared/ui/pagination/pagination.component';

import {
  CreateServiceRequest,
  DeleteServiceRequest,
  EditServiceRequest,
  ServiceEmployee,
} from '../../../domain/models/service-management.model';

import { GetCategoriesUseCase } from '../../../application/use-cases/category-management/get-categories.use-case';
import { CategoryDto } from '../../../infrastructure/api/dtos/category-management.dto';

import { GetLocationsUseCase } from '../../../application/use-cases/location-management/get-locations.use-case';
import { LocationDto } from '../../../infrastructure/api/dtos/location-management.dto';

import { SearchableDropdownComponent } from 'src/app/shared/ui/searchable-dropdown/searchable-dropdown.component';
import { ServiceDto } from '../../../infrastructure/api/dtos/service-management.dto';

interface LocationWorkingHours {
  mon: string;
  tue: string;
  wed: string;
  thu: string;
  fri: string;
  sat: string;
  sun: string;
}

interface LocationDetails {
  id: number;
  name: string;
  address: string;
  city: string;
  country: string;
  phone: string;
  timeZone: string;
  workingHours: LocationWorkingHours;
  isAvailable: boolean;
  createdAt: string;
  updatedAt: string | null;
}

@Component({
  selector: 'app-service-management',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ModalComponent,
    ButtonComponent,
    PaginationComponent,
    SearchableDropdownComponent,
  ],
  templateUrl: './service-management.component.html',
  styleUrl: './service-management.component.scss',
})
export class ServiceManagementComponent implements OnInit {
  readonly store = inject(ServiceManagementStore);

  private readonly getCategoriesUseCase = inject(GetCategoriesUseCase);
  private readonly getLocationsUseCase = inject(GetLocationsUseCase);

  readonly modalOpen = signal(false);
  readonly modalMode = signal<'create' | 'edit'>('create');
  readonly editingService = signal<ServiceDto | null>(null);
  readonly modalError = signal<string | null>(null);

  readonly deleteModalOpen = signal(false);
  readonly serviceToDelete = signal<ServiceDto | null>(null);

  readonly bioModalOpen = signal(false);
  readonly selectedEmployeeBio = signal('');

  readonly descriptionModalOpen = signal(false);
  readonly selectedServiceDescription = signal('');

  readonly locationModalOpen = signal(false);
  readonly selectedLocation = signal<LocationDetails | null>(null);

  readonly workingDays = [
    { key: 'mon', label: 'Monday' },
    { key: 'tue', label: 'Tuesday' },
    { key: 'wed', label: 'Wednesday' },
    { key: 'thu', label: 'Thursday' },
    { key: 'fri', label: 'Friday' },
    { key: 'sat', label: 'Saturday' },
    { key: 'sun', label: 'Sunday' },
  ] as const;

  readonly categoryOptions = signal<CategoryDto[]>([]);
  readonly categoriesLoading = signal(false);
  readonly categoriesHasNextPage = signal(false);
  readonly categoriesPage = signal(1);
  readonly categoryDropdownOpen = signal(false);
  readonly categoriesError = signal<string | null>(null);

  private readonly categoriesPageSize = 10;

  readonly locationOptions = signal<LocationDto[]>([]);
  readonly locationsLoading = signal(false);
  readonly locationsHasNextPage = signal(false);
  readonly locationsPage = signal(1);
  readonly locationDropdownOpen = signal(false);
  readonly locationsError = signal<string | null>(null);

  private readonly locationsPageSize = 10;

  readonly expandedServiceId = signal<number | null>(null);
  readonly serviceEmployees = signal<Record<number, ServiceEmployee[]>>({});
  readonly employeesLoading = signal<number | null>(null);
  readonly employeesErrors = signal<Record<number, string>>({});

  search = '';

  private readonly searchSubject = new Subject<string>();

  form = signal({
    name: '',
    description: '',
    categoryId: 0,
    locationId: 0,
    locationServiceId: 0,
    price: 0,
    durationMinutes: 0,
    isAvailable: true,
  });

  readonly formModalConfig: ModalConfig = {
    size: 'sm',
    shape: 'rectangle',
    borderRadius: '16px',
    background: '#fff',
    color: '#2a1a3e',
    padding: '32px',
  };

  readonly deleteModalConfig: ModalConfig = {
    size: 'sm',
    shape: 'rectangle',
    borderRadius: '16px',
    background: '#fff',
    color: '#2a1a3e',
    padding: '32px',
    closeOnBackdrop: true,
    showCloseButton: true,
  };

  readonly bioModalConfig: ModalConfig = {
    size: 'lg',
    shape: 'rectangle',
    borderRadius: '16px',
    background: '#fff',
    color: '#2a1a3e',
    padding: 'clamp(16px, 4vw, 32px)',
    closeOnBackdrop: true,
    showCloseButton: true,
  };

  constructor() {
    this.searchSubject
      .pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed())
      .subscribe((value) => {
        this.store.setSearch(value);
      });
  }

  ngOnInit(): void {
    this.store.loadServices();
  }

  onSearch(event: Event): void {
    const input = event.target as HTMLInputElement;

    this.search = input.value;

    this.searchSubject.next(input.value);
  }

  onPageChange(page: number): void {
    this.store.changePage(page);
  }

  openCreateModal(): void {
    this.modalMode.set('create');
    this.editingService.set(null);

    this.form.set({
      name: '',
      description: '',
      categoryId: 0,
      locationId: 0,
      locationServiceId: 0,
      price: 0,
      durationMinutes: 0,
      isAvailable: true,
    });

    this.modalError.set(null);
    this.modalOpen.set(true);
  }

  openEditModal(service: ServiceDto): void {
    this.modalMode.set('edit');
    this.editingService.set(service);

    this.form.set({
      name: service.name ?? '',
      description: service.description ?? '',
      categoryId: Number(service.categoryId) || 0,
      locationId: Number(service.locationId) || 0,
      locationServiceId: Number(service.locationId) || 0,
      price: service.price ?? 0,
      durationMinutes: service.durationMinutes ?? 0,
      isAvailable: service.isAvailable ?? true,
    });

    this.modalError.set(null);
    this.modalOpen.set(true);

    if (this.categoryOptions().length === 0) {
      this.loadCategoryPage(true);
    }

    if (this.locationOptions().length === 0) {
      this.loadLocationPage(true);
    }
  }

  closeModal(): void {
    this.modalOpen.set(false);
    this.editingService.set(null);
    this.modalError.set(null);
  }

  updateField(
    field:
      | 'name'
      | 'description'
      | 'categoryId'
      | 'locationId'
      | 'price'
      | 'durationMinutes'
      | 'isAvailable',
    value: string | number | boolean,
  ): void {
    this.form.update((current) => ({
      ...current,
      [field]: value,
    }));

    this.modalError.set(null);
  }

  submit(): void {
    const form = this.form();
    console.log('service.locationId', form.locationId, form.locationServiceId);
    if (!form.name.trim()) {
      this.modalError.set('Name is required.');
      return;
    }

    if (!Number.isInteger(form.categoryId) || form.categoryId <= 0) {
      this.modalError.set('Please select a valid category.');
      return;
    }

    if (!Number.isInteger(form.locationId) || form.locationId <= 0) {
      this.modalError.set('Please select a valid location.');
      return;
    }

    if (!Number.isFinite(form.price) || form.price < 0) {
      this.modalError.set('Please enter a valid price.');
      return;
    }

    if (!Number.isInteger(form.durationMinutes) || form.durationMinutes <= 0) {
      this.modalError.set('Duration must be greater than zero.');
      return;
    }

    if (this.modalMode() === 'create') {
      const request: CreateServiceRequest = {
        name: form.name.trim(),
        description: form.description.trim(),
        categoryId: form.categoryId,
        locationId: form.locationId,
        locationServiceId: form.locationServiceId,
        price: form.price,
        durationMinutes: form.durationMinutes,
        isAvailable: form.isAvailable,
      };

      this.store.createService(request, () => {
        this.closeModal();
      });
    } else {
      const service = this.editingService();

      if (!service) {
        return;
      }

      const request: EditServiceRequest = {
        id: service.id,
        locationServiceId: form.locationServiceId,
        name: form.name.trim(),
        description: form.description.trim(),
        categoryId: form.categoryId,
        locationId: form.locationId,
        price: form.price,
        durationMinutes: form.durationMinutes,
        isAvailable: form.isAvailable,
      };
      console.log('service-management.component', request);
      this.store.editService(request, () => {
        this.closeModal();
      });
    }
  }

  deleteService(service: ServiceDto): void {
    this.serviceToDelete.set(service);
    this.deleteModalOpen.set(true);
  }

  closeDeleteModal(): void {
    this.deleteModalOpen.set(false);
    this.serviceToDelete.set(null);
  }

  confirmDeleteService(): void {
    const service = this.serviceToDelete();

    if (!service) {
      return;
    }

    const request: DeleteServiceRequest = {
      id: service.id,
    };

    this.store.deleteService(request, () => {
      this.closeDeleteModal();
    });
  }

  openCategoryDropdown(): void {
    this.categoryDropdownOpen.set(!this.categoryDropdownOpen());

    if (
      this.categoryDropdownOpen() &&
      this.categoryOptions().length === 0 &&
      !this.categoriesLoading()
    ) {
      this.loadCategoryPage(true);
    }
  }

  loadCategoryPage(reset = false): void {
    if (this.categoriesLoading()) {
      return;
    }

    if (!reset && !this.categoriesHasNextPage()) {
      return;
    }

    if (reset) {
      this.categoriesPage.set(1);
      this.categoryOptions.set([]);
      this.categoriesHasNextPage.set(false);
      this.categoriesError.set(null);
    }

    const page = this.categoriesPage();

    this.categoriesLoading.set(true);
    this.categoriesError.set(null);

    this.getCategoriesUseCase
      .execute({
        page,
        pageSize: this.categoriesPageSize,
        search: '',
      })
      .pipe(finalize(() => this.categoriesLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.categoriesError.set(response.errors.join(', '));
            return;
          }

          const result = response.data;

          this.categoryOptions.update((current) => {
            const existingIds = new Set(current.map((category) => category.id));

            const newCategories = result.data.filter((category) => !existingIds.has(category.id));

            return [...current, ...newCategories];
          });

          this.categoriesHasNextPage.set(result.hasNextPage);
          this.categoriesPage.set(result.page + 1);
        },

        error: () => {
          this.categoriesError.set('Failed to load categories.');
        },
      });
  }

  onCategoryDropdownScroll(event: Event): void {
    const element = event.target as HTMLElement;

    const reachedBottom = element.scrollTop + element.clientHeight >= element.scrollHeight - 40;

    if (reachedBottom && this.categoriesHasNextPage() && !this.categoriesLoading()) {
      this.loadCategoryPage();
    }
  }

  selectCategory(category: CategoryDto): void {
    this.updateField('categoryId', category.id);
    this.categoryDropdownOpen.set(false);
  }

  get selectedCategoryName(): string {
    const selectedId = Number(this.form().categoryId);

    if (!selectedId) {
      return '';
    }

    return (
      this.categoryOptions().find((category) => Number(category.id) === selectedId)?.name ??
      this.editingService()?.categoryName ??
      ''
    );
  }

  onCategoryDropdownOpened(): void {
    if (this.categoryOptions().length === 0 && !this.categoriesLoading()) {
      this.loadCategoryPage(true);
    }
  }

  toggleServiceEmployees(serviceId: number): void {
    if (this.expandedServiceId() === serviceId) {
      this.expandedServiceId.set(null);
      return;
    }

    this.expandedServiceId.set(serviceId);
    this.store.loadServiceEmployees(serviceId);
  }

  openBioModal(bio: string | null): void {
    if (!bio?.trim()) {
      return;
    }

    this.selectedEmployeeBio.set(bio);
    this.bioModalOpen.set(true);
  }

  closeBioModal(): void {
    this.bioModalOpen.set(false);
    this.selectedEmployeeBio.set('');
  }

  openDescriptionModal(description: string | null): void {
    if (!description?.trim()) {
      return;
    }

    this.selectedServiceDescription.set(description);
    this.descriptionModalOpen.set(true);
  }

  closeDescriptionModal(): void {
    this.descriptionModalOpen.set(false);
    this.selectedServiceDescription.set('');
  }

  openLocationDropdown(): void {
    this.locationDropdownOpen.set(!this.locationDropdownOpen());

    if (
      this.locationDropdownOpen() &&
      this.locationOptions().length === 0 &&
      !this.locationsLoading()
    ) {
      this.loadLocationPage(true);
    }
  }

  loadLocationPage(reset = false): void {
    if (this.locationsLoading()) {
      return;
    }

    if (!reset && !this.locationsHasNextPage()) {
      return;
    }

    if (reset) {
      this.locationsPage.set(1);
      this.locationOptions.set([]);
      this.locationsHasNextPage.set(false);
      this.locationsError.set(null);
    }

    const page = this.locationsPage();

    this.locationsLoading.set(true);
    this.locationsError.set(null);

    this.getLocationsUseCase
      .execute({
        page,
        pageSize: this.locationsPageSize,
        search: '',
      })
      .pipe(finalize(() => this.locationsLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.locationsError.set(response.errors.join(', '));
            return;
          }

          const result = response.data;

          this.locationOptions.update((current) => {
            const existingIds = new Set(current.map((location) => location.id));

            const newLocations = result.data.filter((location) => !existingIds.has(location.id));

            return [...current, ...newLocations];
          });

          this.locationsHasNextPage.set(result.hasNextPage);
          this.locationsPage.set(result.page + 1);
        },

        error: () => {
          this.locationsError.set('Failed to load locations.');
        },
      });
  }

  onLocationDropdownScroll(event: Event): void {
    const element = event.target as HTMLElement;

    const reachedBottom = element.scrollTop + element.clientHeight >= element.scrollHeight - 40;

    if (reachedBottom && this.locationsHasNextPage() && !this.locationsLoading()) {
      this.loadLocationPage();
    }
  }

  selectLocation(location: LocationDto): void {
    this.updateField('locationId', location.id);
    this.locationDropdownOpen.set(false);
  }

  get selectedLocationName(): string {
    const selectedId = Number(this.form().locationId);

    if (!selectedId) {
      return '';
    }

    return (
      this.locationOptions().find((location) => Number(location.id) === selectedId)?.name ??
      this.editingService()?.locationName ??
      ''
    );
  }

  onLocationDropdownOpened(): void {
    if (this.locationOptions().length === 0 && !this.locationsLoading()) {
      this.loadLocationPage(true);
    }
  }

  openLocationModal(service: ServiceDto): void {
    const defaultWorkingHours: LocationWorkingHours = {
      mon: '',
      tue: '',
      wed: '',
      thu: '',
      fri: '',
      sat: '',
      sun: '',
    };

    let workingHours: LocationWorkingHours = {
      ...defaultWorkingHours,
    };

    try {
      if (service.locationWorkingHours) {
        const parsed = JSON.parse(service.locationWorkingHours) as Partial<LocationWorkingHours>;

        workingHours = {
          ...defaultWorkingHours,
          ...parsed,
        };
      }
    } catch {
      workingHours = {
        ...defaultWorkingHours,
      };
    }

    this.selectedLocation.set({
      id: service.locationId,
      name: service.locationName,
      address: service.locationAddress,
      city: service.locationCity,
      country: service.locationCountry,
      phone: service.locationPhone,
      timeZone: service.locationTimeZone,
      workingHours,
      isAvailable: service.locationIsAvailable,
      createdAt: service.locationCreatedAt,
      updatedAt: service.locationUpdatedAt,
    });

    this.locationModalOpen.set(true);
  }

  closeLocationModal(): void {
    this.locationModalOpen.set(false);
    this.selectedLocation.set(null);
  }
}
