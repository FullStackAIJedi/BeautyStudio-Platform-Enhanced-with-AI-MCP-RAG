import { Component, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { UserMenuComponent } from '../../../domains/identity/presentation/components/user-menu/user-menu.component';
import { NAVIGATION_ITEMS } from '../navigation/navigation.config';
import { NavigationItem } from '../navigation/navigation.model';
import { PermissionService } from '../../../domains/identity/application/services/permission.service';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive, RouterOutlet, UserMenuComponent],
  templateUrl: './main-layout.component.html',
  styleUrl: './main-layout.component.scss',
})
export class MainLayoutComponent {
  private readonly perm = inject(PermissionService);
  private readonly employeeLinks = computed(() => this.perm.hasNoRoleLevel(1, 10));

  readonly visibleNavigation = computed<NavigationItem[]>(() => {
    return NAVIGATION_ITEMS.map((item) => this.filterItem(item)).filter(
      (item): item is NavigationItem => !!item,
    );
  });

  activeMenu: string | null = null;
  mobileMenuOpen = false;

  openMenu(label: string): void {
    this.activeMenu = label;
  }

  closeMenu(): void {
    this.activeMenu = null;
  }

  toggleMenu(label: string): void {
    this.activeMenu = this.activeMenu === label ? null : label;
  }

  toggleMobileMenu(): void {
    this.mobileMenuOpen = !this.mobileMenuOpen;
  }

  closeAllMenus(): void {
    this.activeMenu = null;
    this.mobileMenuOpen = false;
  }

  private filterItem(item: NavigationItem): NavigationItem | null {
    if (!this.isAllowed(item.minRole, item.roles)) return null;
    if (!item.children?.length) return item;
    const visibleChildren = item.children.filter((child) =>
      this.isAllowed(child.minRole, child.roles),
    );
    if (!visibleChildren.length) return null;
    return { ...item, children: visibleChildren };
  }

  private isAllowed(minRole?: NavigationItem['minRole'], roles?: NavigationItem['roles']): boolean {
    if (roles?.length) return this.perm.hasAnyRole(...roles);
    if (minRole) return this.perm.isAtLeast(minRole);
    return true;
  }
}
