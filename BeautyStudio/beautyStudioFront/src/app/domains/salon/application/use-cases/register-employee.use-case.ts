import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { UserManagementRepository } from '../ports/user-management-repository.port';
import { RegisterEmployeeRequest } from '../../domain/models/managed-user.model';
import { RegisterEmployeeRequestDto } from '../../infrastructure/api/dtos/register-employee-request.dto';

@Injectable({ providedIn: 'root' })
export class RegisterEmployeeUseCase {
  private repo = inject(UserManagementRepository);
  execute(req: RegisterEmployeeRequest): Observable<RegisterEmployeeRequestDto> {
    return this.repo.registerEmployee(req);
  }
}
