import { Component, output, inject, model } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { SHARED_IMPORTS } from 'src/app/theme/shared/shared.module';

@Component({
  selector: 'app-nav-logo',
  imports: [...SHARED_IMPORTS, RouterLink],
  templateUrl: './nav-logo.component.html',
  styleUrl: './nav-logo.component.scss',
})
export class NavLogoComponent {
  router = inject(Router);

  navCollapsed = model<boolean>(false);
  NavCollapse = output();
  windowWidth: number;
  themeMode!: boolean;

  constructor() {
    this.windowWidth = window.innerWidth;
  }

  navCollapse() {
    if (this.windowWidth >= 1025) {
      this.navCollapsed.update((v) => !v);
      this.NavCollapse.emit();
    }
  }

  returnToHome() {
    this.router.navigate(['/default']);
  }
}
