import { Component, computed, effect, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { map } from 'rxjs';

@Component({
  selector: 'app-schedule',
  standalone: true,
  templateUrl: './schedule.component.html',
  styleUrl: './schedule.component.scss',
})
export class ScheduleComponent {
  private readonly route = inject(ActivatedRoute);

  private readonly paramId = toSignal(this.route.paramMap.pipe(map((params) => params.get('id'))), {
    initialValue: this.route.snapshot.paramMap.get('id'),
  });

  readonly scheduleId = signal<string | null>(null);
  readonly hasId = computed(() => this.scheduleId() !== null);

  constructor() {
    effect(() => {
      const id = this.paramId();

      if (id) {
        this.scheduleId.set(id);
      } else {
        this.scheduleId.set(null);
        console.log('Schedule route without id parameter');
      }
    });
  }
}
