import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';

import { ButtonComponent } from 'src/app/shared/ui/button/button.component';
import { PaginationComponent } from 'src/app/shared/ui/pagination/pagination.component';

import { EmployeePickerComponent } from 'src/app/shared/ui/employee-picker/employee-picker.component';
import { PortfolioManagementStore } from '../../stores/portfolio-management.store';
import { PortfolioItemDto } from '../../../infrastructure/api/dtos/portfolio-management.dto';

type ImageField = 'imageUrl1' | 'imageUrl2' | 'imageUrl3' | 'imageUrl4' | 'imageUrl5' | 'imageUrl6';

type FormField =
  | 'employeeId'
  | 'title'
  | 'description'
  | 'serviceId'
  | 'locationId'
  | 'serviceDate'
  | 'tagIds'
  | ImageField;

@Component({
  selector: 'app-portfolio-management',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ModalComponent,
    ButtonComponent,
    PaginationComponent,
    EmployeePickerComponent,
  ],
  templateUrl: './portfolio-management.component.html',
  styleUrl: './portfolio-management.component.scss',
})
export class PortfolioManagementComponent implements OnInit {
  readonly store = inject(PortfolioManagementStore);

  readonly modalOpen = signal(false);
  readonly modalMode = signal<'create' | 'edit'>('create');

  readonly editingPortfolioItem = signal<PortfolioItemDto | null>(null);

  readonly modalError = signal<string | null>(null);

  search = '';

  private readonly searchSubject = new Subject<string>();

  readonly formModalConfig: ModalConfig = {
    size: 'sm',
    shape: 'rectangle',
    borderRadius: '16px',
    background: '#fff',
    color: '#2a1a3e',
    padding: '32px',
  };

  readonly imageFields: {
    key: ImageField;
    label: string;
    required: boolean;
  }[] = [
    { key: 'imageUrl1', label: 'Image 1', required: true },
    { key: 'imageUrl2', label: 'Image 2', required: false },
    { key: 'imageUrl3', label: 'Image 3', required: false },
    { key: 'imageUrl4', label: 'Image 4', required: false },
    { key: 'imageUrl5', label: 'Image 5', required: false },
    { key: 'imageUrl6', label: 'Image 6', required: false },
  ];

  form = signal({
    employeeId: 0,
    title: '',
    description: '',
    serviceId: '',
    locationId: '',
    serviceDate: '',

    imageUrl1: '',
    imageUrl2: '',
    imageUrl3: '',
    imageUrl4: '',
    imageUrl5: '',
    imageUrl6: '',

    tagIds: '',
  });

  // constructor() {
  //   this.searchSubject
  //     .pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed())
  //     .subscribe((value) => this.store.setSearch(value));
  // }
  constructor() {
    this.searchSubject
      .pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed())
      .subscribe((value) => {
        const employeeId = this.form().employeeId;

        if (employeeId > 0) {
          this.store.setSearch(value, employeeId);
        }
      });
  }

  ngOnInit(): void {
    //this.store.loadPortfolioItems();
  }

  // ======================================
  // EMPLOYEE
  // ======================================

  // onEmployeeSelected(employeeId: number): void {
  //   this.updateField('employeeId', employeeId);
  // }
  onEmployeeSelected(employeeId: number): void {
    this.updateField('employeeId', employeeId);
    this.store.currentPage.set(1);
    this.store.loadPortfolioItems(employeeId);
  }

  // ======================================
  // SEARCH AND PAGINATION
  // ======================================

  onSearch(event: Event): void {
    const input = event.target as HTMLInputElement;

    this.search = input.value;

    this.searchSubject.next(input.value);
  }

  // onPageChange(page: number): void {
  //   this.store.changePage(page);
  // }
  onPageChange(page: number): void {
    const employeeId = this.form().employeeId;

    if (employeeId > 0) {
      this.store.changePage(page, employeeId);
    }
  }

  // ======================================
  // MODAL
  // ======================================

  openCreateModal(): void {
    this.modalMode.set('create');

    this.editingPortfolioItem.set(null);

    this.form.set({
      employeeId: 0,
      title: '',
      description: '',
      serviceId: '',
      locationId: '',
      serviceDate: '',

      imageUrl1: '',
      imageUrl2: '',
      imageUrl3: '',
      imageUrl4: '',
      imageUrl5: '',
      imageUrl6: '',

      tagIds: '',
    });

    this.modalError.set(null);

    this.modalOpen.set(true);
  }

  openEditModal(item: PortfolioItemDto): void {
    this.modalMode.set('edit');

    this.editingPortfolioItem.set(item);

    this.form.set({
      employeeId: item.employeeId,
      title: item.title ?? '',
      description: item.description ?? '',

      serviceId: item.serviceId?.toString() ?? '',
      locationId: item.locationId?.toString() ?? '',

      serviceDate: item.serviceDate ? item.serviceDate.substring(0, 10) : '',

      imageUrl1: item.imageUrl1 ?? '',
      imageUrl2: item.imageUrl2 ?? '',
      imageUrl3: item.imageUrl3 ?? '',
      imageUrl4: item.imageUrl4 ?? '',
      imageUrl5: item.imageUrl5 ?? '',
      imageUrl6: item.imageUrl6 ?? '',

      tagIds: '',
    });

    this.modalError.set(null);

    this.modalOpen.set(true);
  }

  closeModal(): void {
    this.modalOpen.set(false);

    this.editingPortfolioItem.set(null);

    this.modalError.set(null);
  }

  // ======================================
  // FORM
  // ======================================

  updateField(field: FormField, value: string | number): void {
    this.form.update((f) => ({
      ...f,
      [field]: value,
    }));

    this.modalError.set(null);
  }

  private parseTagIds(value: string): number[] {
    if (!value.trim()) return [];

    return [
      ...new Set(
        value
          .split(',')
          .map((id) => Number(id.trim()))
          .filter((id) => Number.isInteger(id) && id > 0),
      ),
    ];
  }

  private getImagesFromForm() {
    const f = this.form();

    return {
      imageUrl1: f.imageUrl1.trim(),
      imageUrl2: f.imageUrl2.trim() || null,
      imageUrl3: f.imageUrl3.trim() || null,
      imageUrl4: f.imageUrl4.trim() || null,
      imageUrl5: f.imageUrl5.trim() || null,
      imageUrl6: f.imageUrl6.trim() || null,
    };
  }

  // ======================================
  // SUBMIT
  // ======================================

  submit(): void {
    const f = this.form();

    if (f.employeeId <= 0) {
      this.modalError.set('Employee ID is required.');
      return;
    }

    if (!f.title.trim()) {
      this.modalError.set('Title is required.');
      return;
    }

    if (!f.description.trim()) {
      this.modalError.set('Description is required.');
      return;
    }

    if (!f.locationId || Number(f.locationId) <= 0) {
      this.modalError.set('Valid Location ID is required.');
      return;
    }

    if (!f.imageUrl1.trim()) {
      this.modalError.set('Image 1 is required.');
      return;
    }

    if (!f.serviceDate) {
      this.modalError.set('Service date is required.');
      return;
    }

    const serviceId = f.serviceId.trim() ? Number(f.serviceId) : null;

    if (serviceId !== null && (!Number.isInteger(serviceId) || serviceId <= 0)) {
      this.modalError.set('Invalid Service ID.');
      return;
    }

    const locationId = Number(f.locationId);

    if (!Number.isInteger(locationId) || locationId <= 0) {
      this.modalError.set('Invalid Location ID.');
      return;
    }

    const images = this.getImagesFromForm();

    if (this.modalMode() === 'create') {
      const tagIds = this.parseTagIds(f.tagIds);

      this.store.createPortfolioItem(
        {
          employeeId: f.employeeId,
          serviceId,
          title: f.title.trim(),
          description: f.description.trim(),
          locationId,
          ...images,
          serviceDate: f.serviceDate,
          tagIds,
        },
        f.employeeId,
        () => this.closeModal(),
      );
    } else {
      const item = this.editingPortfolioItem();

      if (!item) return;

      this.store.editPortfolioItem(
        {
          id: item.id,
          employeeId: f.employeeId,
          title: f.title.trim(),
          description: f.description.trim(),
          serviceId,
          locationId,
          ...images,
          serviceDate: f.serviceDate,
        },
        f.employeeId,
        () => this.closeModal(),
      );
    }
  }

  // ======================================
  // IMAGES
  // ======================================

  getImages(item: PortfolioItemDto): string[] {
    return [
      item.imageUrl1,
      item.imageUrl2,
      item.imageUrl3,
      item.imageUrl4,
      item.imageUrl5,
      item.imageUrl6,
    ].filter((url): url is string => !!url?.trim());
  }

  // ======================================
  // DELETE
  // ======================================

  deletePortfolioItem(item: PortfolioItemDto): void {
    if (!confirm(`Delete portfolio item "${item.title}"?`)) {
      return;
    }

    this.store.deletePortfolioItem(
      {
        employeeId: item.employeeId,
        id: item.id,
      },
      item.employeeId,
    );
  }
}
