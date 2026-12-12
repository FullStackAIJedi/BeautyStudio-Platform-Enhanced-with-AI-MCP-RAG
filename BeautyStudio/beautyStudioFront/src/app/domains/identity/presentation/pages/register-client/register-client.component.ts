import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { AuthStore } from '../../stores/auth.store';
import { RegisterClientRequestDto } from '../../../infrastructure/api/dtos/register-client-request.dto';

@Component({
  selector: 'app-register-client',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register-client.component.html',
  styleUrl: './register-client.component.scss',
})
export class RegisterClientComponent {
  private readonly router = inject(Router);
  private readonly authStore = inject(AuthStore);
  private readonly fb = inject(FormBuilder);

  readonly form = this.fb.group({
    firstName: ['', [Validators.required]],
    lastName: ['', [Validators.required]],
    userName: ['', Validators.required],
    avatar: [],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    confirmPassword: ['', [Validators.required]],
    phoneNumber: [],
  });

  register(request: RegisterClientRequestDto): void {
    this.authStore.registerClient(request, () => {
      this.router.navigate(['/login']);
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();

    if (value.password !== value.confirmPassword) {
      this.form.get('confirmPassword')?.setErrors({ passwordMismatch: true });
      this.form.get('confirmPassword')?.markAsTouched();
      return;
    }

    this.register({
      firstName: value.firstName ?? '',
      lastName: value.lastName ?? '',
      userName: value.userName ?? '',
      avatar: value.avatar ?? 'https://api.dicebear.com/9.x/thumbs/svg?seed=User&radius=50',
      email: value.email ?? '',
      password: value.password ?? '',
      confirmPassword: value.confirmPassword ?? '',
      phoneNumber: value.phoneNumber ?? '+353 000 000 000',
      roleId: 1,
    });
  }
}
