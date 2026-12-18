import {
  Component,
  Input,
  Output,
  EventEmitter,
  inject,
  forwardRef,
  signal,
  computed,
  HostListener,
  ElementRef,
} from '@angular/core';

import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

import { CommonModule } from '@angular/common';

import { EmployeePickerConfig, DEFAULT_EMPLOYEE_PICKER_CONFIG } from './employee-picker.models';
import { UserManagementStore } from 'src/app/domains/salon/presentation/stores/user-management.store';
import { EmployeeDropdownDto } from 'src/app/domains/salon/domain/models/employee-dropdown.models';

@Component({
  selector: 'app-employee-picker',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-picker.component.html',
  styleUrl: './employee-picker.component.scss',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => EmployeePickerComponent),
      multi: true,
    },
  ],
})
export class EmployeePickerComponent implements ControlValueAccessor {
  private readonly store = inject(UserManagementStore);
  private readonly elementRef = inject(ElementRef);

  @Input() config: EmployeePickerConfig = {};
  @Input() placeholder = 'Choose User';
  @Input() disabled = false;
  @Output() employeeSelected = new EventEmitter<number>();

  @Input() multiple = false;
  @Output() employeesSelected = new EventEmitter<EmployeeDropdownDto[]>();
  readonly selectedEmployees = signal<EmployeeDropdownDto[]>([]);

  readonly isOpen = signal(false);
  readonly fullName = signal('');
  readonly selectedEmployee = signal<EmployeeDropdownDto | null>(null);

  readonly employees = this.store.employeeDropdownItems;

  readonly loading = this.store.employeeDropdownLoading;
  readonly error = this.store.employeeDropdownError;
  readonly hasMore = this.store.employeeDropdownHasNextPage;

  readonly styles = computed(() => ({
    ...DEFAULT_EMPLOYEE_PICKER_CONFIG,
    ...this.config,
  }));

  private onChange: (value: number | null) => void = () => {};
  private onTouched: () => void = () => {};

  private lastRequestedEmployeeId: number | null = null;

  writeValue(employeeId: number | null): void {
    if (employeeId === null || employeeId === undefined) {
      this.selectedEmployee.set(null);
      this.lastRequestedEmployeeId = null;
      return;
    }

    this.lastRequestedEmployeeId = employeeId;

    const employee = this.employees().find((item) => item.employeeId === employeeId);

    if (employee) {
      this.selectedEmployee.set(employee);
    }
  }

  registerOnChange(fn: (value: number | null) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(disabled: boolean): void {
    this.disabled = disabled;
  }

  toggleDropdown(): void {
    if (this.disabled) return;

    this.isOpen.update((value) => !value);

    if (this.isOpen()) {
      this.onTouched();

      if (this.employees().length === 0) {
        this.loadInitialEmployees();
      }
    }
  }

  closeDropdown(): void {
    this.isOpen.set(false);
  }

  loadInitialEmployees(): void {
    this.store.loadEmployeeDropdown('', '');
  }

  search(): void {
    const nameParts = this.fullName().trim().split(/\s+/).filter(Boolean);

    const firstName = nameParts[0] ?? '';
    const lastName = nameParts.slice(1).join(' ');

    this.store.loadEmployeeDropdown(firstName, lastName);
  }

  clearSearch(): void {
    this.fullName.set('');
  }

  onListScroll(event: Event): void {
    const element = event.target as HTMLElement;

    const nearBottom = element.scrollTop + element.clientHeight >= element.scrollHeight - 30;

    if (nearBottom && this.hasMore() && !this.loading()) {
      this.store.loadMoreEmployeeDropdown();
    }
  }

  selectEmployee(employee: EmployeeDropdownDto): void {
    if (this.multiple) {
      const current = this.selectedEmployees();

      const exists = current.some((item) => item.employeeId === employee.employeeId);

      const updated = exists
        ? current.filter((item) => item.employeeId !== employee.employeeId)
        : [...current, employee];

      this.selectedEmployees.set(updated);
      this.employeesSelected.emit(updated);
      this.onTouched();

      return;
    }

    this.selectedEmployee.set(employee);
    this.onChange(employee.employeeId);
    this.onTouched();
    this.employeeSelected.emit(employee.employeeId);
    this.closeDropdown();
  }
  isEmployeeSelected(employee: EmployeeDropdownDto): boolean {
    if (this.multiple) {
      return this.selectedEmployees().some((item) => item.employeeId === employee.employeeId);
    }

    return this.selectedEmployee()?.employeeId === employee.employeeId;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.closeDropdown();
    }
  }

  onSearchKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      event.preventDefault();
      this.search();
    }

    if (event.key === 'Escape') {
      this.closeDropdown();
    }
  }

  getFullName(employee: EmployeeDropdownDto): string {
    return `${employee.firstName} ${employee.lastName}`;
  }

  trackByEmployee(_index: number, employee: EmployeeDropdownDto): number {
    return employee.employeeId;
  }
}
