import { Injectable, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';

import { GetSkillsUseCase } from '../../application/use-cases/skill-management/get-skills.use-case';
import { CreateSkillUseCase } from '../../application/use-cases/skill-management/create-skill.use-case';
import { EditSkillUseCase } from '../../application/use-cases/skill-management/edit-skill.use-case';
import { DeleteSkillUseCase } from '../../application/use-cases/skill-management/delete-skill.use-case';
import { GetEmployeeSkillsByIdUseCase } from '../../application/use-cases/skill-management/get-employee-skills-by-id.use-case';

import {
  SkillPaginationRequest,
  CreateSkillRequest,
  EditSkillRequest,
  DeleteSkillRequest,
} from '../../domain/models/skill.model';

import { EmployeeSkillDto, SkillDto } from '../../infrastructure/api/dtos/skill-management.dto';

@Injectable({ providedIn: 'root' })
export class SkillManagementStore {
  private getSkillsUseCase = inject(GetSkillsUseCase);
  private createSkillUseCase = inject(CreateSkillUseCase);
  private editSkillUseCase = inject(EditSkillUseCase);
  private deleteSkillUseCase = inject(DeleteSkillUseCase);
  private getEmployeeSkillsByIdUseCase = inject(GetEmployeeSkillsByIdUseCase);

  readonly skills = signal<SkillDto[]>([]);
  readonly employeeSkills = signal<EmployeeSkillDto[]>([]);

  // General skills pagination
  readonly currentPage = signal(1);
  readonly pageSize = signal(10);
  readonly totalCount = signal(0);
  readonly totalPages = signal(0);
  readonly hasNextPage = signal(false);

  // Employee skills pagination
  readonly employeeCurrentPage = signal(1);
  readonly employeePageSize = signal(10);
  readonly employeeHasNextPage = signal(false);
  readonly employeeSearch = signal('');

  readonly search = signal('');
  readonly isLoading = signal(false);
  readonly error = signal<string | null>(null);

  // Loads the general paginated skills list.
  loadSkills(): void {
    this.isLoading.set(true);
    this.error.set(null);

    const request: SkillPaginationRequest = {
      page: this.currentPage(),
      pageSize: this.pageSize(),
      search: this.search(),
    };

    this.getSkillsUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            this.skills.set([]);
            return;
          }

          const result = response.data;

          this.skills.set(result.data);
          this.currentPage.set(result.page);
          this.pageSize.set(result.pageSize);
          this.totalCount.set(result.totalCount);
          this.totalPages.set(result.totalPages);
          this.hasNextPage.set(result.hasNextPage);
        },
        error: () => {
          this.error.set('Failed to load skills');
          this.skills.set([]);
        },
      });
  }

  loadEmployeeSkills(
    employeeId: number,
    page: number = this.employeeCurrentPage(),
    pageSize: number = this.employeePageSize(),
    search: string = this.employeeSearch(),
  ): void {
    this.employeeCurrentPage.set(page);
    this.employeePageSize.set(pageSize);
    this.employeeSearch.set(search);

    this.isLoading.set(true);
    this.error.set(null);

    this.getEmployeeSkillsByIdUseCase
      .execute(employeeId, page, pageSize, search)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            this.employeeSkills.set([]);
            this.employeeHasNextPage.set(false);
            return;
          }

          const result = response.data;

          this.employeeSkills.set(result.data);
          this.employeeCurrentPage.set(result.page);
          this.employeePageSize.set(result.pageSize);
          this.employeeHasNextPage.set(result.hasNextPage);
        },
        error: () => {
          this.error.set('Failed to load employee skills');
          this.employeeSkills.set([]);
          this.employeeHasNextPage.set(false);
        },
      });
  }

  changePage(page: number): void {
    if (page < 1 || page > this.totalPages() || page === this.currentPage()) {
      return;
    }

    this.currentPage.set(page);
    this.loadSkills();
  }

  setSearch(value: string): void {
    this.search.set(value);
    this.currentPage.set(1);
    this.loadSkills();
  }

  createSkill(request: CreateSkillRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.createSkillUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            return;
          }

          this.loadEmployeeSkills(
            request.employeeId,
            this.employeeCurrentPage(),
            this.employeePageSize(),
            this.employeeSearch(),
          );

          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to create skill');
        },
      });
  }

  editSkill(request: EditSkillRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.editSkillUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            return;
          }

          this.loadEmployeeSkills(
            request.employeeId,
            this.employeeCurrentPage(),
            this.employeePageSize(),
            this.employeeSearch(),
          );

          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to edit skill');
        },
      });
  }

  deleteSkill(request: DeleteSkillRequest, onSuccess?: () => void): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.deleteSkillUseCase
      .execute(request)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (response) => {
          if (!response.succeeded) {
            this.error.set(response.errors.join(', '));
            return;
          }

          const currentPage = this.employeeCurrentPage();
          const pageSize = this.employeePageSize();
          const search = this.employeeSearch();

          const isLastItemOnPage = this.employeeSkills().length === 1;

          const targetPage = currentPage > 1 && isLastItemOnPage ? currentPage - 1 : currentPage;

          this.loadEmployeeSkills(request.employeeId, targetPage, pageSize, search);

          onSuccess?.();
        },
        error: () => {
          this.error.set('Failed to delete skill');
        },
      });
  }
}
