import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { SkillManagementStore } from '../../stores/skill-management.store';
import { SkillDto } from '../../../infrastructure/api/dtos/skill-management.dto';
import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';
import { ButtonComponent } from 'src/app/shared/ui/button/button.component';
import { PaginationComponent } from 'src/app/shared/ui/pagination/pagination.component';
import { EmployeePickerComponent } from 'src/app/shared/ui/employee-picker/employee-picker.component';

@Component({
  selector: 'app-skill-management',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ModalComponent,
    ButtonComponent,
    PaginationComponent,
    EmployeePickerComponent,
  ],
  templateUrl: './skill-management.component.html',
  styleUrl: './skill-management.component.scss',
})
export class SkillManagementComponent implements OnInit {
  readonly store = inject(SkillManagementStore);

  readonly modalOpen = signal(false);
  readonly modalMode = signal<'create' | 'edit'>('create');
  readonly editingSkill = signal<SkillDto | null>(null);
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
    skillName: '',
    skillLevel: 1,
  });

  constructor() {
    this.searchSubject
      .pipe(debounceTime(400), distinctUntilChanged(), takeUntilDestroyed())
      .subscribe((value) => this.store.setSearch(value));
  }

  ngOnInit(): void {
    this.store.loadSkills();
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
    this.editingSkill.set(null);
    this.form.set({ employeeId: 0, skillName: '', skillLevel: 1 });
    this.modalError.set(null);
    this.modalOpen.set(true);
  }

  openEditModal(skill: SkillDto): void {
    this.modalMode.set('edit');
    this.editingSkill.set(skill);
    this.form.set({
      employeeId: skill.employeeId,
      skillName: skill.skillName,
      skillLevel: skill.skillLevel,
    });
    this.modalError.set(null);
    this.modalOpen.set(true);
  }

  closeModal(): void {
    this.modalOpen.set(false);
    this.editingSkill.set(null);
    this.modalError.set(null);
  }

  updateField(field: 'employeeId' | 'skillName' | 'skillLevel', value: string | number): void {
    this.form.update((f) => ({ ...f, [field]: value }));
    this.modalError.set(null);
  }

  submit(): void {
    const f = this.form();
    if (f.employeeId <= 0) {
      this.modalError.set('Employee ID is required.');
      return;
    }
    if (!f.skillName.trim()) {
      this.modalError.set('Skill name is required.');
      return;
    }
    if (f.skillLevel < 1 || f.skillLevel > 5) {
      this.modalError.set('Skill level must be between 1 and 5.');
      return;
    }

    if (this.modalMode() === 'create') {
      this.store.createSkill(
        {
          employeeId: f.employeeId,
          skillName: f.skillName.trim(),
          skillLevel: f.skillLevel,
        },
        () => this.closeModal(),
      );
    } else {
      const skill = this.editingSkill();
      if (!skill) return;
      this.store.editSkill(
        {
          id: skill.id,
          employeeId: f.employeeId,
          skillName: f.skillName.trim(),
          skillLevel: f.skillLevel,
        },
        () => this.closeModal(),
      );
    }
  }

  deleteSkill(skill: SkillDto): void {
    if (!confirm(`Delete skill "${skill.skillName}"?`)) return;

    this.store.deleteSkill({
      employeeId: skill.employeeId,
      skillIds: [skill.id],
    });
  }
}
