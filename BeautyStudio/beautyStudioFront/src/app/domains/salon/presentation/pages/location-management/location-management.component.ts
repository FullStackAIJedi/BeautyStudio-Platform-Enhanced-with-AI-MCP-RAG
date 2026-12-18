import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { LocationManagementStore } from '../../stores/location-management.store';
import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';
import { ButtonComponent } from 'src/app/shared/ui/button/button.component';
import { PaginationComponent } from 'src/app/shared/ui/pagination/pagination.component';
import {
  LocationDto,
  WorkingHoursDay,
} from '../../../infrastructure/api/dtos/location-management.dto';
import { WorkingHoursPickerComponent } from 'src/app/shared/ui/working-hours-picker/working-hours-picker.component';

@Component({
  selector: 'app-location-management',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ModalComponent,
    ButtonComponent,
    PaginationComponent,
    WorkingHoursPickerComponent,
  ],
  templateUrl: './location-management.component.html',
  styleUrl: './location-management.component.scss',
})
export class LocationManagementComponent implements OnInit {
  readonly store = inject(LocationManagementStore);

  readonly modalOpen = signal(false);
  readonly modalMode = signal<'create' | 'edit'>('create');
  readonly editingLocation = signal<LocationDto | null>(null);
  readonly modalError = signal<string | null>(null);

  readonly deleteModalOpen = signal(false);
  readonly locationToDelete = signal<LocationDto | null>(null);

  search = '';

  private readonly searchSubject = new Subject<string>();
  readonly workingHoursViewOpen = signal(false);
  readonly selectedLocationName = signal('');
  readonly viewingWorkingHours = signal<WorkingHoursDay[]>([]);

  form = signal({
    name: '',
    address: '',
    city: '',
    country: '',
    phone: '',
    timeZone: '',
    workingHours: '{"mon":"09:00-18:00"}',
    isAvailable: true,
  });

  readonly workingHoursViewModalConfig: ModalConfig = {
    size: 'xl',
    shape: 'rectangle',
    borderRadius: '16px',
    background: '#fff',
    color: '#2a1a3e',
    padding: '32px',
    maxWidth: '900px',
    maxHeight: '90vh',
    closeOnBackdrop: true,
    showCloseButton: true,
  };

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

  constructor() {
    this.searchSubject
      .pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed())
      .subscribe((value) => this.store.setSearch(value));
  }

  ngOnInit(): void {
    this.store.loadLocations();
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
    this.editingLocation.set(null);

    this.form.set({
      name: '',
      address: '',
      city: '',
      country: '',
      phone: '',
      timeZone: '',
      workingHours: '{"mon":"09:00-18:00"}',
      isAvailable: true,
    });

    this.modalError.set(null);
    this.modalOpen.set(true);
  }

  openEditModal(location: LocationDto): void {
    this.modalMode.set('edit');
    this.editingLocation.set(location);

    this.form.set({
      name: location.name,
      address: location.address,
      city: location.city,
      country: location.country,
      phone: location.phone ?? '',
      timeZone: location.timeZone ?? '',
      workingHours: location.workingHours ?? '{}',
      isAvailable: location.isAvailable,
    });

    this.modalError.set(null);
    this.modalOpen.set(true);
  }

  closeModal(): void {
    this.modalOpen.set(false);
    this.editingLocation.set(null);
    this.modalError.set(null);
  }

  updateField(
    field:
      | 'name'
      | 'address'
      | 'city'
      | 'country'
      | 'phone'
      | 'timeZone'
      | 'workingHours'
      | 'isAvailable',
    value: string | boolean,
  ): void {
    this.form.update((f) => ({ ...f, [field]: value }));
    this.modalError.set(null);
  }

  submit(): void {
    const f = this.form();

    if (!f.name.trim()) {
      this.modalError.set('Name is required.');
      return;
    }

    if (!f.address.trim()) {
      this.modalError.set('Address is required.');
      return;
    }

    if (!f.city.trim()) {
      this.modalError.set('City is required.');
      return;
    }

    if (!f.country.trim()) {
      this.modalError.set('Country is required.');
      return;
    }

    try {
      JSON.parse(f.workingHours);
    } catch {
      this.modalError.set('Working Hours must contain valid JSON.');
      return;
    }

    if (this.modalMode() === 'create') {
      this.store.createLocation({
        name: f.name.trim(),
        address: f.address.trim(),
        city: f.city.trim(),
        country: f.country.trim(),
        phone: f.phone.trim(),
        timeZone: f.timeZone.trim(),
        workingHours: f.workingHours.trim(),
        isAvailable: f.isAvailable,
      });

      this.closeModal();
    } else {
      const location = this.editingLocation();

      if (!location) return;

      this.store.updateLocation(location.id, {
        name: f.name.trim(),
        address: f.address.trim(),
        city: f.city.trim(),
        country: f.country.trim(),
        phone: f.phone.trim(),
        timeZone: f.timeZone.trim(),
        workingHours: f.workingHours.trim(),
        isAvailable: f.isAvailable,
      });

      this.closeModal();
    }
  }

  deleteLocation(location: LocationDto): void {
    this.locationToDelete.set(location);
    this.deleteModalOpen.set(true);
  }

  closeDeleteModal(): void {
    this.deleteModalOpen.set(false);
    this.locationToDelete.set(null);
  }

  confirmDeleteLocation(): void {
    const location = this.locationToDelete();

    if (!location) {
      return;
    }

    this.store.deleteLocation(location.id);
    this.closeDeleteModal();
  }

  openWorkingHoursModal(location: LocationDto): void {
    const dayDefinitions = [
      { key: 'mon', label: 'Monday' },
      { key: 'tue', label: 'Tuesday' },
      { key: 'wed', label: 'Wednesday' },
      { key: 'thu', label: 'Thursday' },
      { key: 'fri', label: 'Friday' },
      { key: 'sat', label: 'Saturday' },
      { key: 'sun', label: 'Sunday' },
    ];

    let parsed: Record<string, string> = {};

    try {
      parsed = location.workingHours ? JSON.parse(location.workingHours) : {};
    } catch {
      parsed = {};
    }

    const days: WorkingHoursDay[] = dayDefinitions.map((day) => {
      const hours = parsed[day.key] ?? '';
      const separatorIndex = hours.indexOf('-');

      if (!hours || separatorIndex === -1) {
        return {
          ...day,
          start: '',
          end: '',
          closed: true,
        };
      }

      return {
        ...day,
        start: hours.substring(0, separatorIndex).trim(),
        end: hours.substring(separatorIndex + 1).trim(),
        closed: false,
      };
    });

    this.selectedLocationName.set(location.name);
    this.viewingWorkingHours.set(days);
    this.workingHoursViewOpen.set(true);
  }

  closeWorkingHoursModal(): void {
    this.workingHoursViewOpen.set(false);
    this.selectedLocationName.set('');
    this.viewingWorkingHours.set([]);
  }
}
