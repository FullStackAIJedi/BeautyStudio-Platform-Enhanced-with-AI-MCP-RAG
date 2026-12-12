import { AfterViewInit, Component, effect, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule, Location, LocationStrategy } from '@angular/common';
import { RouterModule } from '@angular/router';

import { ConfigurationComponent } from './configuration/configuration.component';
import { NavBarComponent } from './nav-bar/nav-bar.component';
import { NavigationComponent } from './navigation/navigation.component';
import { ConfigService } from '../../../shared/service/config.service';

@Component({
  selector: 'app-berry-layout',
  imports: [
    CommonModule,
    NavigationComponent,
    NavBarComponent,
    ConfigurationComponent,
    RouterModule,
  ],
  templateUrl: './berry-layout.component.html',
  styleUrl: './berry-layout.component.scss',
})
export class BerryLayoutComponent implements AfterViewInit {
  private location = inject(Location);
  private locationStrategy = inject(LocationStrategy);
  cdr = inject(ChangeDetectorRef);
  private layoutState = inject(ConfigService);

  currentLayout!: string;
  navCollapsed = false;
  navCollapsedMob = false;
  windowWidth!: number;

  constructor() {
    effect(() => {
      this.navCollapsedMob = this.layoutState.navCollapsedMob();
      this.cdr.detectChanges();
    });
  }

  ngAfterViewInit() {
    this.windowWidth = window.innerWidth;
    this.cdr.detectChanges();
  }

  private isThemeLayout(layout: string) {
    this.currentLayout = layout;
  }

  navMobClick() {
    this.layoutState.toggleNavCollapsedMob();
    if (
      document.querySelector('app-navigation.pc-sidebar')?.classList.contains('navbar-collapsed')
    ) {
      document.querySelector('app-navigation.pc-sidebar')?.classList.remove('navbar-collapsed');
    }
  }

  handleKeyDown(event: KeyboardEvent): void {
    if (event.key === 'Escape') {
      this.closeMenu();
    }
  }

  closeMenu() {
    this.layoutState.toggleNavCollapsedMob();
  }
}
