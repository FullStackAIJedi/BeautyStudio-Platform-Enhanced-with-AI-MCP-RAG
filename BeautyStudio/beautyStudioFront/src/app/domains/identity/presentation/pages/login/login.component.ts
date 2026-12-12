import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { AuthStore } from '../../stores/auth.store';
import { LoginRequestDto } from '../../../infrastructure/api/dtos/login-request.dto';
import { PermissionService } from '../../../application/services/permission.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  private readonly perm = inject(PermissionService);
  readonly authStore = inject(AuthStore);
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);

  readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  });

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();

    this.authStore
      .login({
        email: value.email ?? '',
        password: value.password ?? '',
      } satisfies LoginRequestDto)
      .subscribe({
        next: (response) => {
          //console.log('LOGIN SUCCESS - API RESPONSE:', response);
          const target = this.perm.isAtLeast('Stylist') ? '/dashboard' : '/profile';
          this.router.navigateByUrl(target);
        },
        error: () => {
          // error-ът вече е в store-а → темплейтът го показва през authStore.error()
        },
      });
  }
}
