// // import { Component, inject } from '@angular/core';
// // import { CommonModule } from '@angular/common';
// // import { FormsModule } from '@angular/forms';
// // import { Router, RouterLink } from '@angular/router';
// // import { UserManagementStore } from '../../stores/user-management.store';
// // import { RegisterEmployeeRequest, UserRole } from '../../../domain/models/managed-user.model';

// // @Component({
// //   selector: 'app-register-employee',
// //   imports: [CommonModule, FormsModule, RouterLink],
// //   templateUrl: './register-employee.component.html',
// // })
// // export class RegisterEmployeeComponent {
// //   private store = inject(UserManagementStore);
// //   private router = inject(Router);

// //   storeError = this.store.error;
// //   isLoading = this.store.isLoading;
// //   roles: UserRole[] = ['Boss', 'Salon Director', 'Salon Manager', 'Stylist'];

// //   form: RegisterEmployeeRequest = {
// //     email: '',
// //     password: '',
// //     firstName: '',
// //     lastName: '',
// //     userName: '',
// //     phoneNumber: '',
// //     roleId: 0,
// //   };

// //   onSubmit(): void {
// //     this.store.registerEmployee(this.form, () => {
// //       this.router.navigate(['/dashboard/management/users']);
// //     });
// //   }
// // }

// import { Component, inject } from '@angular/core';
// import { CommonModule } from '@angular/common';
// import { FormsModule } from '@angular/forms';
// import { Router, RouterLink } from '@angular/router';

// import { UserManagementStore } from '../../stores/user-management.store';
// import {
//   RegisterEmployeeRequest,
//   ROLE_LEVELS,
//   RoleName,
// } from '../../../domain/models/managed-user.model';

// @Component({
//   selector: 'app-register-employee',
//   imports: [CommonModule, FormsModule, RouterLink],
//   templateUrl: './register-employee.component.html',
// })
// export class RegisterEmployeeComponent {
//   private store = inject(UserManagementStore);
//   private router = inject(Router);
//   constructor() {
//     console.log('ROLE_LEVELS:', ROLE_LEVELS);
//     console.log('ROLES:', this.roles);
//   }
//   storeError = this.store.error;
//   isLoading = this.store.isLoading;

//   roles = Object.entries(ROLE_LEVELS).map(([name, id]) => ({
//     name: name as RoleName,
//     id,
//   }));

//   form: RegisterEmployeeRequest = {
//     email: '',
//     password: '',
//     firstName: '',
//     lastName: '',
//     userName: '',
//     phoneNumber: '',
//     roleId: ROLE_LEVELS.Stylist,
//   };

//   onSubmit(): void {
//     this.store.registerEmployee(this.form, () => {
//       this.router.navigate(['/dashboard/management/users']);
//     });
//   }
// }
