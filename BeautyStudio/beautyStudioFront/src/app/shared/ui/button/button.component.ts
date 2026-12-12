import { Component, EventEmitter, Input, Output, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';

export type ButtonVariant = 'solid' | 'outline' | 'ghost' | 'link';
export type ButtonSize = 'xs' | 'sm' | 'md' | 'lg' | 'xl';
export type ButtonShape = 'rectangle' | 'pill' | 'circle' | 'square';

export interface ButtonConfig {
  variant?: ButtonVariant;
  size?: ButtonSize;
  shape?: ButtonShape;
  background?: string;
  color?: string;
  borderColor?: string;
  borderWidth?: string;
  borderRadius?: string;
  fontSize?: string;
  fontWeight?: string | number;
  padding?: string;
  width?: string;
  height?: string;
  minWidth?: string;
  maxWidth?: string;
  letterSpacing?: string;
  textTransform?: 'none' | 'uppercase' | 'lowercase' | 'capitalize';
  boxShadow?: string;
  transition?: string;
  hoverBackground?: string;
  hoverColor?: string;
  hoverBorderColor?: string;
  hoverTransform?: string;
  disabled?: boolean;
  loading?: boolean;
  fullWidth?: boolean;
  iconOnly?: boolean;
}

@Component({
  selector: 'app-button',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './button.component.html',
  styleUrl: './button.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ButtonComponent {
  @Input() config: ButtonConfig = {};
  @Input() type: 'button' | 'submit' | 'reset' = 'button';

  @Output() clicked = new EventEmitter<MouseEvent>();

  get classes(): string {
    const c = this.config;
    const out = ['app-button'];

    out.push(`btn-variant-${c.variant ?? 'solid'}`);
    out.push(`btn-size-${c.size ?? 'md'}`);

    if (c.shape) {
      out.push(`btn-shape-${c.shape}`);
    }

    if (c.fullWidth) out.push('btn-full-width');
    if (c.iconOnly) out.push('btn-icon-only');
    if (c.disabled) out.push('btn-disabled');
    if (c.loading) out.push('btn-loading');

    return out.join(' ');
  }

  get styles(): Record<string, string> {
    const c = this.config;
    const s: Record<string, string> = {};
    if (c.background) s['background'] = c.background;
    if (c.color) s['color'] = c.color;
    if (c.borderColor) s['border-color'] = c.borderColor;
    if (c.borderWidth) s['border-width'] = c.borderWidth;
    if (c.borderRadius) s['border-radius'] = c.borderRadius;
    if (c.fontSize) s['font-size'] = c.fontSize;
    if (c.fontWeight) s['font-weight'] = String(c.fontWeight);
    if (c.padding) s['padding'] = c.padding;
    if (c.width) s['width'] = c.width;
    if (c.height) s['height'] = c.height;
    if (c.minWidth) s['min-width'] = c.minWidth;
    if (c.maxWidth) s['max-width'] = c.maxWidth;
    if (c.letterSpacing) s['letter-spacing'] = c.letterSpacing;
    if (c.textTransform) s['text-transform'] = c.textTransform;
    if (c.boxShadow) s['box-shadow'] = c.boxShadow;
    if (c.transition) s['transition'] = c.transition;
    if (c.hoverBackground) s['--btn-hover-bg'] = c.hoverBackground;
    if (c.hoverColor) s['--btn-hover-color'] = c.hoverColor;
    if (c.hoverBorderColor) s['--btn-hover-border'] = c.hoverBorderColor;
    if (c.hoverTransform) s['--btn-hover-transform'] = c.hoverTransform;

    return s;
  }

  onClick(event: MouseEvent): void {
    if (this.config.disabled || this.config.loading) {
      event.preventDefault();
      event.stopPropagation();
      return;
    }
    this.clicked.emit(event);
  }
}
