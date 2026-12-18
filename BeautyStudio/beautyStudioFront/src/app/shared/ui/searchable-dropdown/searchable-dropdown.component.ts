import {
  Component,
  ElementRef,
  EventEmitter,
  HostListener,
  Input,
  Output,
  ViewChild,
  OnChanges,
  SimpleChanges,
} from '@angular/core';
import { CommonModule } from '@angular/common';

export interface SearchableDropdownOption {
  id: number;
  name: string;
}

@Component({
  selector: 'app-searchable-dropdown',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './searchable-dropdown.component.html',
  styleUrl: './searchable-dropdown.component.scss',
})
export class SearchableDropdownComponent implements OnChanges {
  @Input() label = '';
  @Input() placeholder = 'Select an option';

  @Input() options: SearchableDropdownOption[] = [];
  @Input() selectedId: number | null = null;
  @Input() selectedNameFallback = '';

  @Input() loading = false;
  @Input() hasNextPage = false;
  @Input() error: string | null = null;

  @Input() disabled = false;

  @Output() selectionChange = new EventEmitter<number>();
  @Output() loadMore = new EventEmitter<void>();
  @Output() opened = new EventEmitter<void>();
  @Output() retry = new EventEmitter<void>();

  @ViewChild('dropdownMenu')
  dropdownMenu?: ElementRef<HTMLElement>;

  isOpen = false;
  searchTerm = '';

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['disabled'] && this.disabled) {
      this.closeDropdown();
    }
  }

  get selectedOption(): SearchableDropdownOption | undefined {
    return this.options.find((option) => Number(option.id) === Number(this.selectedId));
  }

  get selectedName(): string {
    return this.selectedOption?.name ?? this.selectedNameFallback;
  }

  toggleDropdown(): void {
    if (this.disabled) {
      return;
    }

    if (this.isOpen) {
      this.closeDropdown();
      return;
    }

    this.isOpen = true;
    this.searchTerm = '';
    this.opened.emit();
  }

  closeDropdown(): void {
    this.isOpen = false;
    this.searchTerm = '';
  }

  selectOption(option: SearchableDropdownOption): void {
    this.selectionChange.emit(option.id);
    this.closeDropdown();
  }

  onSearchChange(value: string): void {
    this.searchTerm = value;
  }

  onMenuScroll(event: Event): void {
    const element = event.target as HTMLElement;

    const reachedBottom = element.scrollTop + element.clientHeight >= element.scrollHeight - 40;

    if (reachedBottom && this.hasNextPage && !this.loading && !this.error) {
      this.loadMore.emit();
    }
  }

  onRetry(): void {
    this.retry.emit();
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (!this.isOpen) {
      return;
    }

    const target = event.target as HTMLElement;

    if (!target.closest('.searchable-dropdown')) {
      this.closeDropdown();
    }
  }

  @HostListener('document:keydown.escape')
  onEscape(): void {
    this.closeDropdown();
  }
}
