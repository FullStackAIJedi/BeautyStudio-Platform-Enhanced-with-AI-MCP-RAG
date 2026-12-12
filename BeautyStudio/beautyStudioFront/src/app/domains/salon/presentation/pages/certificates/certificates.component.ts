import { Component, inject, OnInit, signal, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';

import { CertificationManagementStore } from '../../stores/certification-management.store';
import { EmployeeManagementStore } from '../../stores/employee-management.store';

import { EmployeeCertificationOutputDto } from '../../../infrastructure/api/dtos/certification-management.dto';

import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';
import { ButtonComponent } from 'src/app/shared/ui/button/button.component';
import { STORAGE_PORT } from 'src/app/core/local-storage/storage.port';
import { PaginationComponent } from 'src/app/shared/ui/pagination/pagination.component';

@Component({
  selector: 'app-certificates',
  standalone: true,
  imports: [CommonModule, ModalComponent, ButtonComponent, PaginationComponent],
  templateUrl: './certificates.component.html',
  styleUrl: './certificates.component.scss',
})
export class CertificatesComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly storage = inject(STORAGE_PORT);

  readonly employeeStore = inject(EmployeeManagementStore);
  readonly store = inject(CertificationManagementStore);

  private readonly currentUserIdKey = 'auth.currentUserId';
  private readonly currentEmployeeIdKey = 'employee.currentId';

  // userId от URL: /certificates/8004
  readonly userId = Number(this.route.snapshot.paramMap.get('id'));

  // employeeId на потребителя от URL
  employeeId: number | null = null;

  private loadedEmployeeId: number | null = null;

  readonly isEditModalOpen = signal(false);
  readonly editingCertificate = signal<EmployeeCertificationOutputDto | null>(null);
  readonly modalError = signal<string | null>(null);

  readonly form = signal({
    employeeId: 0,
    title: '',
    issuer: '',
    certificateNumber: '',
    issuedAt: '',
    expiresAt: '',
    documentUrl: '',
  });

  readonly isDeleteModalOpen = signal(false);
  readonly deletingCertificate = signal<EmployeeCertificationOutputDto | null>(null);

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
  };

  constructor() {
    if (!Number.isInteger(this.userId) || this.userId <= 0) {
      console.error('Invalid user ID in route.');
      return;
    }

    // Намираме служителя по userId от URL.
    this.employeeStore.loadEmployeeDetails(this.userId);

    // Изчакваме данните за конкретния служител.
    effect(() => {
      const employee = this.employeeStore.selectedEmployee();

      if (!employee || employee.userId !== this.userId) {
        return;
      }

      this.employeeId = employee.id;

      if (
        !Number.isInteger(employee.id) ||
        employee.id <= 0 ||
        this.loadedEmployeeId === employee.id
      ) {
        return;
      }

      this.loadedEmployeeId = employee.id;

      // Зареждаме сертификатите на потребителя от URL.
      this.store.loadEmployeeCertifications(employee.id);
    });
  }

  ngOnInit(): void {
    if (!Number.isInteger(this.userId) || this.userId <= 0) {
      console.error('Invalid user ID in route.');
    }
  }

  get currentPage(): number {
    return this.store.employeeCurrentPage();
  }

  get hasNextPage(): boolean {
    return this.store.employeeHasNextPage();
  }

  readonly pageSize = 10;

  private getStoredId(key: string): number | null {
    const id = this.storage.get<number>(key);

    return id !== null && Number.isFinite(Number(id)) && Number(id) > 0 ? Number(id) : null;
  }

  get currentUserId(): number | null {
    return this.getStoredId(this.currentUserIdKey);
  }

  get currentEmployeeId(): number | null {
    return this.getStoredId(this.currentEmployeeIdKey);
  }

  get isOwnProfile(): boolean {
    return (
      this.currentUserId !== null &&
      Number.isFinite(this.userId) &&
      this.currentUserId === this.userId
    );
  }

  get canManageCertificates(): boolean {
    return (
      this.isOwnProfile &&
      this.employeeId !== null &&
      this.currentEmployeeId !== null &&
      this.employeeId === this.currentEmployeeId
    );
  }

  // Сертификатите се вземат директно от Store.
  get certifications(): EmployeeCertificationOutputDto[] {
    return this.store.employeeCertifications();
  }

  get firstName(): string {
    return this.certifications[0]?.firstName ?? history.state?.firstName ?? '';
  }

  get lastName(): string {
    return this.certifications[0]?.lastName ?? history.state?.lastName ?? '';
  }

  openEditModal(certificate: EmployeeCertificationOutputDto): void {
    if (!this.canManageCertificates) {
      return;
    }

    if (this.employeeId === null) {
      this.modalError.set('Employee information is not available.');
      return;
    }

    this.modalError.set(null);
    this.editingCertificate.set(certificate);

    this.form.set({
      employeeId: this.employeeId,
      title: certificate.title,
      issuer: certificate.issuer ?? '',
      certificateNumber: certificate.certificateNumber ?? '',
      issuedAt: certificate.issuedAt?.substring(0, 10) ?? '',
      expiresAt: certificate.expiresAt?.substring(0, 10) ?? '',
      documentUrl: certificate.documentUrl ?? '',
    });

    this.isEditModalOpen.set(true);
  }

  closeEditModal(): void {
    this.isEditModalOpen.set(false);
    this.editingCertificate.set(null);
    this.modalError.set(null);
  }

  updateField(
    field: 'title' | 'issuer' | 'certificateNumber' | 'issuedAt' | 'expiresAt' | 'documentUrl',
    value: string,
  ): void {
    this.form.update((current) => ({
      ...current,
      [field]: value,
    }));

    this.modalError.set(null);
  }

  submitEdit(): void {
    const certificate = this.editingCertificate();
    const formValue = this.form();

    if (!certificate || !this.canManageCertificates) {
      return;
    }

    const employeeId = this.employeeId;

    if (employeeId === null) {
      this.modalError.set('Employee information is not available.');
      return;
    }

    if (!formValue.title.trim()) {
      this.modalError.set('Title is required.');
      return;
    }

    if (this.store.isLoading()) {
      return;
    }

    const updatedCertificate = {
      id: certificate.id,
      employeeId,
      title: formValue.title.trim(),
      issuer: formValue.issuer.trim() || null,
      certificateNumber: formValue.certificateNumber.trim() || null,
      issuedAt: formValue.issuedAt || null,
      expiresAt: formValue.expiresAt || null,
      documentUrl: formValue.documentUrl.trim() || null,
    };

    this.modalError.set(null);

    this.store.editCertification(updatedCertificate, () => {
      this.closeEditModal();
    });
  }

  openDeleteModal(certificate: EmployeeCertificationOutputDto): void {
    if (!this.canManageCertificates || this.store.isLoading()) {
      return;
    }

    if (this.employeeId === null) {
      return;
    }

    this.deletingCertificate.set(certificate);
    this.isDeleteModalOpen.set(true);
  }

  closeDeleteModal(): void {
    this.isDeleteModalOpen.set(false);
    this.deletingCertificate.set(null);
  }

  confirmDelete(): void {
    const certificate = this.deletingCertificate();

    if (!certificate || !this.canManageCertificates || this.store.isLoading()) {
      return;
    }

    const employeeId = this.employeeId;

    if (employeeId === null) {
      return;
    }

    this.store.deleteCertification({
      employeeId,
      certificationIds: [certificate.id],
    });

    this.closeDeleteModal();
  }

  onPageChange(page: number): void {
    if (
      this.employeeId === null ||
      this.store.isLoading() ||
      page < 1 ||
      page === this.store.employeeCurrentPage()
    ) {
      return;
    }

    if (page > this.store.employeeCurrentPage() && !this.store.employeeHasNextPage()) {
      return;
    }

    this.store.changeEmployeePage(this.employeeId, page);
  }

  onSearch(value: string): void {
    if (this.employeeId === null) {
      return;
    }

    this.store.setEmployeeSearch(this.employeeId, value);
  }

  goBack(): void {
    window.history.back();
  }
}
