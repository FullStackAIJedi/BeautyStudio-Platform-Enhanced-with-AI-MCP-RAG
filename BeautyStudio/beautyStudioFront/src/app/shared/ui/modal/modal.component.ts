import {
  Component,
  EventEmitter,
  Input,
  Output,
  ChangeDetectionStrategy,
  signal,
  computed,
} from '@angular/core';
import { CommonModule } from '@angular/common';

export type ModalSize = 'sm' | 'md' | 'lg' | 'xl';
export type ModalShape = 'rectangle' | 'square' | 'circle';
export type ModalCircleSize = 'sm' | 'md' | 'lg';

export interface ModalConfig {
  size?: ModalSize;
  shape?: ModalShape;
  circleSize?: ModalCircleSize;
  borderRadius?: string;
  background?: string;
  color?: string;
  fontSize?: string;
  padding?: string;
  closeOnBackdrop?: boolean;
  showCloseButton?: boolean;
  maxWidth?: string;
  maxHeight?: string;
  customClass?: string;
}

@Component({
  selector: 'app-modal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './modal.component.html',
  styleUrl: './modal.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ModalComponent {
  @Input() open = false;
  @Input() config: ModalConfig = {};
  @Input() title = '';

  @Output() closed = new EventEmitter<void>();

  readonly isOpen = signal(false);

  ngOnChanges(): void {
    this.isOpen.set(this.open);
  }

  get modalClasses(): string {
    const c = this.config;
    const classes = ['modal-panel'];
    if (c.size) classes.push(`modal-size-${c.size}`);
    if (c.shape) classes.push(`modal-shape-${c.shape}`);
    if (c.shape === 'circle' && c.circleSize) classes.push(`modal-circle-${c.circleSize}`);
    return classes.join(' ');
  }

  get modalStyles(): Record<string, string> {
    const c = this.config;
    const styles: Record<string, string> = {};
    if (c.borderRadius) styles['border-radius'] = c.borderRadius;
    if (c.background) styles['background'] = c.background;
    if (c.color) styles['color'] = c.color;
    if (c.fontSize) styles['font-size'] = c.fontSize;
    if (c.padding) styles['padding'] = c.padding;
    if (c.maxWidth) styles['max-width'] = c.maxWidth;
    if (c.maxHeight) styles['max-height'] = c.maxHeight;
    return styles;
  }

  onBackdropClick(): void {
    if (this.config.closeOnBackdrop !== false) {
      this.close();
    }
  }

  close(): void {
    this.isOpen.set(false);
    this.open = false;
    this.closed.emit();
  }

  onKeydown(event: KeyboardEvent): void {
    if (event.key === 'Escape') this.close();
  }
}
