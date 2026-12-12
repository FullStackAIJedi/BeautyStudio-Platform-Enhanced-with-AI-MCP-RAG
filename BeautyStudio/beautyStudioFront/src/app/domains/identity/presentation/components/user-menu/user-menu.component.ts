import { Component, computed, HostListener, inject } from '@angular/core';

import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthStore } from '../../stores/auth.store';
import { PermissionService } from '../../../application/services/permission.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-user-menu',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './user-menu.component.html',
  styleUrl: './user-menu.component.scss',
})
export class UserMenuComponent {
  private readonly router = inject(Router);
  private readonly authStore = inject(AuthStore);
  private readonly perm = inject(PermissionService);
  private readonly employeeLinks = computed(() => this.perm.hasNoRoleLevel(1));

  isMenuOpen = false;
  isEditing = false;

  editProfile = {
    firstName: '',
    lastName: '',
    phoneNumber: '',
    avatar: '',
    email: '',
    userName: '',
  };

  get user() {
    return this.authStore.user();
  }

  get loading() {
    return this.authStore.loading();
  }

  get updating() {
    return this.authStore.updatingProfile();
  }

  initials(): string {
    const u = this.user;

    if (!u) {
      return '?';
    }

    const first = u.firstName?.[0] ?? '';
    const last = u.lastName?.[0] ?? '';

    return (first + last).toUpperCase() || '?';
  }

  toggleMenu(): void {
    this.isMenuOpen = !this.isMenuOpen;

    if (this.isMenuOpen) {
      this.authStore.refreshCurrentUser();
    } else {
      this.isEditing = false;
    }
  }

  closeMenu(): void {
    this.isMenuOpen = false;
    this.isEditing = false;
  }

  openEditProfile(): void {
    const user = this.user;

    if (!user) {
      return;
    }

    this.editProfile = {
      firstName: user.firstName ?? '',
      lastName: user.lastName ?? '',
      phoneNumber: user.phoneNumber ?? '',
      avatar: user.avatar ?? '',
      email: user.email ?? '',
      userName: user.userName ?? '',
    };

    this.isEditing = true;
  }

  cancelEdit(): void {
    this.isEditing = false;
  }

  saveProfile(): void {
    if (this.updating) {
      return;
    }

    this.authStore.updateProfile(
      {
        firstName: this.editProfile.firstName.trim(),
        lastName: this.editProfile.lastName.trim(),
        phoneNumber: this.editProfile.phoneNumber.trim(),
        avatar: this.editProfile.avatar.trim(),
        email: this.editProfile.email.trim(),
        userName: this.editProfile.userName.trim(),
      },
      (callback) => {
        this.isEditing = false;
        callback();
      },
    );
  }

  logout(): void {
    this.closeMenu();

    this.authStore.logout(() => {
      this.router.navigateByUrl('/login');
    });
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const target = event.target as HTMLElement;

    if (!target.closest('.user-menu')) {
      this.closeMenu();
    }
  }
}
