import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-icon',
  standalone: true,
  template: `<span class="app-icon">{{ emoji }}</span>`,
  styles: [
    `
      .app-icon {
        width: 36px;
        height: 36px;
        flex-shrink: 0;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 18px;
        background: #f5f5f5;
        border-radius: 10px;
      }
    `,
  ],
})
export class AppIconComponent {
  @Input({ required: true }) name = '';

  get emoji(): string {
    const map: Record<string, string> = {
      'layout-dashboard': '📊',
      users: '👥',
      'user-round': '👤',
      'shield-check': '🛡️',
      'contact-round': '🪪',
      'calendar-days': '🗓️',
      calendar: '📅',
      'calendar-clock': '⏰',
      scissors: '✂️',
      list: '📋',
      folders: '📁',
      package: '📦',
      boxes: '📦',
      clock: '🕐',
      'chart-no-axes-combined': '📈',
      settings: '⚙️',
    };
    return map[this.name] ?? '•';
  }
}
