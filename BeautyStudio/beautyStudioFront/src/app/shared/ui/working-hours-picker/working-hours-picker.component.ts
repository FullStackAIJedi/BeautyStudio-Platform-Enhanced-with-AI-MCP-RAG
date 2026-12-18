import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';

import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';

type DayKey = 'mon' | 'tue' | 'wed' | 'thu' | 'fri' | 'sat' | 'sun';
type TimeField = 'start' | 'end';

interface WorkingDay {
  key: DayKey;
  label: string;
  start: string;
  end: string;
  closed: boolean;
}

@Component({
  selector: 'app-working-hours-picker',
  standalone: true,
  imports: [CommonModule, ModalComponent],
  templateUrl: './working-hours-picker.component.html',
  styleUrl: './working-hours-picker.component.scss',
})
export class WorkingHoursPickerComponent {
  @Input() value = '';
  @Input({ required: true }) config!: ModalConfig;

  @Output() valueChange = new EventEmitter<string>();

  modalOpen = false;
  modalError = '';

  readonly workingHoursModalConfig: ModalConfig = {
    size: 'xl',
    maxWidth: '900px',
    maxHeight: '90vh',
    closeOnBackdrop: false,
    showCloseButton: true,
  };

  private readonly defaultDays: WorkingDay[] = [
    { key: 'mon', label: 'Monday', start: '', end: '', closed: true },
    { key: 'tue', label: 'Tuesday', start: '', end: '', closed: true },
    { key: 'wed', label: 'Wednesday', start: '', end: '', closed: true },
    { key: 'thu', label: 'Thursday', start: '', end: '', closed: true },
    { key: 'fri', label: 'Friday', start: '', end: '', closed: true },
    { key: 'sat', label: 'Saturday', start: '', end: '', closed: true },
    { key: 'sun', label: 'Sunday', start: '', end: '', closed: true },
  ];

  days: WorkingDay[] = this.cloneDays(this.defaultDays);

  openModal(): void {
    this.parseValue(this.value);
    this.modalError = '';
    this.modalOpen = true;
  }

  closeModal(): void {
    this.modalOpen = false;
    this.modalError = '';
  }

  onTimeChange(dayKey: DayKey, field: TimeField, event: Event): void {
    const input = event.target as HTMLInputElement;
    const day = this.days.find((d) => d.key === dayKey);

    if (!day) return;

    day[field] = input.value;
    this.modalError = '';
  }

  onClosedChange(dayKey: DayKey, event: Event): void {
    const input = event.target as HTMLInputElement;
    const day = this.days.find((d) => d.key === dayKey);

    if (!day) return;

    day.closed = !input.checked;

    if (input.checked) {
      day.start = '09:00';
      day.end = '18:00';
    } else {
      day.start = '';
      day.end = '';
    }

    this.modalError = '';
  }

  confirm(): void {
    const workingHours: Record<string, string> = {};

    for (const day of this.days) {
      if (!day.closed) {
        if (!day.start || !day.end) {
          this.modalError = `Please select both times for ${day.label}.`;
          return;
        }

        if (day.start >= day.end) {
          this.modalError = `End time must be after start time for ${day.label}.`;
          return;
        }

        workingHours[day.key] = `${day.start}-${day.end}`;
      } else {
        workingHours[day.key] = '';
      }
    }

    this.value = JSON.stringify(workingHours);
    this.valueChange.emit(this.value);
    this.closeModal();
  }

  get hasWorkingHours(): boolean {
    try {
      const parsed = JSON.parse(this.value || '{}') as Record<string, string>;
      return Object.values(parsed).some((value) => !!value);
    } catch {
      return false;
    }
  }

  private parseValue(value: string): void {
    let parsed: Record<string, string> = {};

    try {
      parsed = value ? JSON.parse(value) : {};
    } catch {
      parsed = {};
    }

    this.days = this.defaultDays.map((day) => {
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
  }

  private cloneDays(days: WorkingDay[]): WorkingDay[] {
    return days.map((day) => ({ ...day }));
  }
}
