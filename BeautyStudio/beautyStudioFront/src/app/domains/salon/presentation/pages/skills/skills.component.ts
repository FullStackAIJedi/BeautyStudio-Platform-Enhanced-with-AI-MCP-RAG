import { Component, inject, ChangeDetectorRef, OnInit, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';
import { DeleteSkillRequest, EditSkillRequest } from '../../../domain/models/skill.model';
import { SkillManagementStore } from '../../stores/skill-management.store';
import { EmployeeManagementStore } from '../../stores/employee-management.store';
import { STORAGE_PORT } from 'src/app/core/local-storage/storage.port';
import { PaginationComponent } from 'src/app/shared/ui/pagination/pagination.component';

export interface SkillDto {
  id: number;
  skillName: string;
  skillLevel: number;
  verifiedAt?: string | null;
  verifiedByEmployeeId?: number | null;
}

@Component({
  selector: 'app-skills',
  standalone: true,
  imports: [CommonModule, ModalComponent, PaginationComponent],
  templateUrl: './skills.component.html',
  styleUrl: './skills.component.scss',
})
export class SkillsComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly storage = inject(STORAGE_PORT);

  readonly employeeStore = inject(EmployeeManagementStore);
  readonly store = inject(SkillManagementStore);

  private readonly currentUserIdKey = 'auth.currentUserId';
  private readonly currentEmployeeIdKey = 'employee.currentId';

  // User ID from URL: /skills/8004
  readonly userId = Number(this.route.snapshot.paramMap.get('id'));

  // Employee ID
  employeeId: number | null = null;

  private loadedEmployeeId: number | null = null;

  firstName = history.state?.firstName ?? '';
  lastName = history.state?.lastName ?? '';

  // Skills from the currently loaded backend page.
  get skills(): SkillDto[] {
    return this.store.employeeSkills();
  }

  readonly starRatings = [1, 2, 3, 4, 5];

  // Server-side pagination
  readonly pageSize = 10;

  // Current employee page from Store.
  get currentPage(): number {
    return this.store.employeeCurrentPage();
  }

  // Whether another employee page exists.
  get hasNextPage(): boolean {
    return this.store.employeeHasNextPage();
  }

  isEditModalOpen = false;
  editingSkill: SkillDto | null = null;
  modalError: string | null = null;

  form = {
    skillName: '',
    skillLevel: 1,
  };

  readonly formModalConfig: ModalConfig = {
    size: 'sm',
    shape: 'rectangle',
    borderRadius: '16px',
    background: '#fff',
    color: '#2a1a3e',
    padding: '32px',
  };

  isDeleteModalOpen = false;
  deletingSkill: SkillDto | null = null;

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

    // Load employee by user ID.
    this.employeeStore.loadEmployeeDetails(this.userId);

    // Wait until employee details are available.
    effect(() => {
      const employee = this.employeeStore.selectedEmployee();

      if (!employee || employee.userId !== this.userId) {
        return;
      }

      this.employeeId = employee.id;

      this.firstName = employee.firstName ?? this.firstName;
      this.lastName = employee.lastName ?? this.lastName;

      if (
        !Number.isInteger(employee.id) ||
        employee.id <= 0 ||
        this.loadedEmployeeId === employee.id
      ) {
        return;
      }

      this.loadedEmployeeId = employee.id;

      // Always load the first page when opening this employee.
      this.store.loadEmployeeSkills(employee.id, 1, this.pageSize);
    });
  }

  ngOnInit(): void {
    if (!Number.isInteger(this.userId) || this.userId <= 0) {
      console.error('Invalid user ID in route.');
    }
  }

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

  get canManageSkills(): boolean {
    return (
      this.isOwnProfile &&
      this.employeeId !== null &&
      this.currentEmployeeId !== null &&
      this.employeeId === this.currentEmployeeId
    );
  }

  // Load the selected page from backend.
  changePage(page: number): void {
    if (
      page < 1 ||
      page === this.currentPage ||
      this.store.isLoading() ||
      this.employeeId === null
    ) {
      return;
    }

    // Do not request a next page if backend says there is none.
    if (page > this.currentPage && !this.hasNextPage) {
      return;
    }

    this.store.loadEmployeeSkills(this.employeeId, page, this.pageSize);
  }

  // Reload the currently selected page.
  private reloadCurrentPage(): void {
    if (this.employeeId === null) {
      return;
    }

    this.store.loadEmployeeSkills(this.employeeId, this.currentPage, this.pageSize);
  }

  // Open edit modal.
  openEditModal(skill: SkillDto): void {
    if (!this.canManageSkills) {
      return;
    }

    if (this.employeeId === null) {
      this.modalError = 'Employee information is not available.';
      return;
    }

    this.editingSkill = skill;

    this.form = {
      skillName: skill.skillName,
      skillLevel: skill.skillLevel,
    };

    this.modalError = null;
    this.isEditModalOpen = true;
  }

  updateSkillName(value: string): void {
    this.form = {
      ...this.form,
      skillName: value,
    };

    this.modalError = null;
  }

  updateSkillLevel(value: number): void {
    this.form = {
      ...this.form,
      skillLevel: value,
    };

    this.modalError = null;
  }

  closeEditModal(): void {
    this.isEditModalOpen = false;
    this.editingSkill = null;
    this.modalError = null;

    this.cdr.detectChanges();
  }

  // Submit edit request.
  submitEdit(): void {
    if (!this.canManageSkills || !this.editingSkill) {
      return;
    }

    const employeeId = this.employeeId;

    if (employeeId === null) {
      this.modalError = 'Employee information is not available.';
      return;
    }

    const skillName = this.form.skillName.trim();

    if (!skillName) {
      this.modalError = 'Skill name is required.';
      return;
    }

    if (
      !Number.isInteger(this.form.skillLevel) ||
      this.form.skillLevel < 1 ||
      this.form.skillLevel > 5
    ) {
      this.modalError = 'Skill level must be between 1 and 5.';
      return;
    }

    const request: EditSkillRequest = {
      id: this.editingSkill.id,
      employeeId,
      skillName,
      skillLevel: this.form.skillLevel,
      verifiedByEmployeeId: this.editingSkill.verifiedByEmployeeId ?? null,
      verifiedAt: this.editingSkill.verifiedAt ?? null,
    };

    this.store.editSkill(request, () => {
      this.closeEditModal();
    });
  }

  // Open delete confirmation modal.
  openDeleteModal(skill: SkillDto): void {
    if (!this.canManageSkills || this.store.isLoading()) {
      return;
    }

    if (this.employeeId === null) {
      return;
    }

    this.deletingSkill = skill;
    this.isDeleteModalOpen = true;

    this.cdr.detectChanges();
  }

  closeDeleteModal(): void {
    this.isDeleteModalOpen = false;
    this.deletingSkill = null;

    this.cdr.detectChanges();
  }

  // Confirm delete request.
  confirmDelete(): void {
    const skill = this.deletingSkill;

    if (!skill || !this.canManageSkills || this.store.isLoading()) {
      return;
    }

    const employeeId = this.employeeId;

    if (employeeId === null) {
      return;
    }

    const request: DeleteSkillRequest = {
      employeeId,
      skillIds: [skill.id],
    };

    this.store.deleteSkill(request, () => {
      this.closeDeleteModal();
    });
  }

  goBack(): void {
    window.history.back();
  }
}
