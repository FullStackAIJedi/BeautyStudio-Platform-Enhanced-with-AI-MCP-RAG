import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CertificationManagementStore } from '../../stores/certification-management.store';
import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';
import { ButtonComponent } from 'src/app/shared/ui/button/button.component';
import { PaginationComponent } from 'src/app/shared/ui/pagination/pagination.component';
import { CertificationDto } from '../../../infrastructure/api/dtos/certification-management.dto';
import { EmployeePickerComponent } from 'src/app/shared/ui/employee-picker/employee-picker.component';

@Component({
  selector: 'app-certification-management',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ModalComponent,
    ButtonComponent,
    PaginationComponent,
    EmployeePickerComponent,
  ],
  templateUrl: './certification-management.component.html',
  styleUrl: './certification-management.component.scss',
})
export class CertificationManagementComponent implements OnInit {
  readonly store = inject(CertificationManagementStore);

  readonly modalOpen = signal(false);
  readonly modalMode = signal<'create' | 'edit'>('create');
  readonly editingCertification = signal<CertificationDto | null>(null);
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

  form = signal({
    employeeId: 0,
    title: '',
    issuer: '',
    certificateNumber: '',
    issuedAt: '',
    expiresAt: '',
    documentUrl: '',
  });

  constructor() {
    this.searchSubject
      .pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed())
      .subscribe((value) => this.store.setSearch(value));
  }

  ngOnInit(): void {
    this.store.loadCertifications();
  }

  onEmployeeSelected(employeeId: number): void {
    this.updateField('employeeId', employeeId);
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
    this.editingCertification.set(null);
    this.form.set({
      employeeId: 0,
      title: '',
      issuer: '',
      certificateNumber: '',
      issuedAt: '',
      expiresAt: '',
      documentUrl: '',
    });
    this.modalError.set(null);
    this.modalOpen.set(true);
  }

  openEditModal(certification: CertificationDto): void {
    this.modalMode.set('edit');
    this.editingCertification.set(certification);
    this.form.set({
      employeeId: certification.employeeId,
      title: certification.title,
      issuer: certification.issuer ?? '',
      certificateNumber: certification.certificateNumber ?? '',
      issuedAt: certification.issuedAt ? certification.issuedAt.substring(0, 10) : '',
      expiresAt: certification.expiresAt ? certification.expiresAt.substring(0, 10) : '',
      documentUrl: certification.documentUrl ?? '',
    });

    this.modalError.set(null);
    this.modalOpen.set(true);
  }

  closeModal(): void {
    this.modalOpen.set(false);
    this.editingCertification.set(null);
    this.modalError.set(null);
  }

  updateField(
    field:
      | 'employeeId'
      | 'title'
      | 'issuer'
      | 'certificateNumber'
      | 'issuedAt'
      | 'expiresAt'
      | 'documentUrl',
    value: string | number,
  ): void {
    this.form.update((f) => ({ ...f, [field]: value }));
    this.modalError.set(null);
  }

  submit(): void {
    const f = this.form();
    console.log('submit', f);
    if (f.employeeId <= 0) {
      this.modalError.set('Employee ID is required.');
      return;
    }
    if (!f.title.trim()) {
      this.modalError.set('Title is required.');
      return;
    }

    if (this.modalMode() === 'create') {
      this.store.createCertification(
        {
          employeeId: f.employeeId,
          title: f.title.trim(),
          issuer: f.issuer.trim() || null,
          certificateNumber: f.certificateNumber.trim() || null,
          issuedAt: f.issuedAt || null,
          expiresAt: f.expiresAt || null,
          documentUrl: f.documentUrl.trim() || null,
        },
        () => this.closeModal(),
      );
    } else {
      const cert = this.editingCertification();
      if (!cert) return;
      this.store.editCertification(
        {
          id: cert.id,
          employeeId: f.employeeId,
          title: f.title.trim(),
          issuer: f.issuer.trim() || null,
          certificateNumber: f.certificateNumber.trim() || null,
          issuedAt: f.issuedAt || null,
          expiresAt: f.expiresAt || null,
          documentUrl: f.documentUrl.trim() || null,
        },
        () => {
          this.store.loadCertifications();
          this.closeModal();
        },
      );
    }
  }

  deleteCertification(cert: CertificationDto): void {
    if (!confirm(`Delete certification "${cert.title}"?`)) return;

    this.store.deleteCertification({
      employeeId: cert.employeeId,
      certificationIds: [cert.id],
    });
  }
}
