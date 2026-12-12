import { Component, inject } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { ROLE_LEVELS, RoleName } from '../../../domain/models/role.model';
import { AuthStore } from '../../stores/auth.store';
import { UserManagementStore } from 'src/app/domains/salon/presentation/stores/user-management.store';

@Component({
  selector: 'app-register-employee',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register-employee.component.html',
})
export class RegisterEmployeeComponent {
  private fb = inject(FormBuilder);
  private router = inject(Router);

  readonly authStore = inject(AuthStore);
  private userManagementStore = inject(UserManagementStore);

  readonly roles = Object.entries(ROLE_LEVELS).map(([name, id]) => ({
    name: name as RoleName,
    id,
  }));

  readonly form = this.fb.nonNullable.group(
    {
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      userName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      phoneNumber: ['', Validators.required],
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', Validators.required],
      roleId: [4, [Validators.required, Validators.min(1), Validators.max(10)]],
      avatar: [],
    },
    {
      validators: this.passwordMatchValidator,
    },
  );

  private passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const password = control.get('password')?.value;
    const confirmPassword = control.get('confirmPassword')?.value;

    return password === confirmPassword ? null : { passwordsMismatch: true };
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { confirmPassword, ...request } = this.form.getRawValue();

    this.userManagementStore.registerEmployee(request, () => {
      this.router.navigate(['/dashboard/management/users']);
    });
  }
}
