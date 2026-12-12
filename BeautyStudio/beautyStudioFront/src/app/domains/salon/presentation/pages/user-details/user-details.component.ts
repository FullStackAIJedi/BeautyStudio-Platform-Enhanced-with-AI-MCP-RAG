// import { Component, inject, OnInit } from '@angular/core';
// import { CommonModule } from '@angular/common';
// import { ActivatedRoute, RouterLink } from '@angular/router';
// import { FormsModule } from '@angular/forms';
// import { UserManagementStore } from '../../stores/user-management.store';
// import { UserRole } from '../../../domain/models/managed-user.model';

// @Component({
//   selector: 'app-user-details',
//   imports: [CommonModule, RouterLink, FormsModule],
//   templateUrl: './user-details.component.html',
// })
// export class UserDetailsComponent implements OnInit {
//   private route = inject(ActivatedRoute);
//   store = inject(UserManagementStore);
//   selectedRole: UserRole | undefined;

//   ngOnInit(): void {
//     const id = this.route.snapshot.paramMap.get('id');
//     if (id) this.store.loadUserById(Number(id));
//   }

//   onAssign(): void {
//     const user = this.store.selectedUser();
//     if (user && this.selectedRole) this.store.assignRole(user.id, this.selectedRole);
//   }

//   onRemove(role: UserRole): void {
//     const user = this.store.selectedUser();
//     if (user) this.store.removeRole(user.id, role);
//   }
// }
