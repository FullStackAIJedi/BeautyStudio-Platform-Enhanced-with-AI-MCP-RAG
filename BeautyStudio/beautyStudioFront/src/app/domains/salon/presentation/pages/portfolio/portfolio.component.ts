import { Component, HostListener, effect, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

import { PortfolioItemDto } from '../../../infrastructure/api/dtos/portfolio-management.dto';
import { ModalComponent, ModalConfig } from 'src/app/shared/ui/modal/modal.component';
import { STORAGE_PORT } from 'src/app/core/local-storage/storage.port';

import { EmployeeManagementStore } from '../../stores/employee-management.store';
import { PortfolioManagementStore } from '../../stores/portfolio-management.store';
import { EditPortfolioItemRequest } from '../../../domain/models/portfolio-management.model';
import { PaginationComponent } from 'src/app/shared/ui/pagination/pagination.component';
@Component({
  selector: 'app-portfolio',
  standalone: true,
  imports: [CommonModule, ModalComponent, ReactiveFormsModule, PaginationComponent],
  templateUrl: './portfolio.component.html',
  styleUrl: './portfolio.component.scss',
})
export class PortfolioComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);
  private readonly storage = inject(STORAGE_PORT);

  readonly employeeStore = inject(EmployeeManagementStore);
  readonly store = inject(PortfolioManagementStore);

  private readonly currentUserIdKey = 'auth.currentUserId';
  private readonly currentEmployeeIdKey = 'employee.currentId';
  private readonly mockPortfolio: PortfolioItemDto[] = [
    {
      id: 1,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 1,
      title: 'Classic Haircut',
      description: 'Classic men haircut with precise finishing.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      serviceDate: '2026-01-05',
      tags: [
        { id: 1, name: 'Haircut' },
        { id: 2, name: 'Classic' },
      ],
    },
    {
      id: 2,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 2,
      title: 'Modern Fade',
      description: 'Low skin fade with textured top. Low skin fade with textured top.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      serviceDate: '2026-01-08',
      tags: [{ id: 3, name: 'Fade' }],
    },
    {
      id: 3,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 3,
      title: 'Balayage',
      description: 'Natural-looking blonde balayage.',
      locationId: 2,
      imageUrl1: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      serviceDate: '2026-01-10',
      tags: [{ id: 4, name: 'Color' }],
    },
    {
      id: 4,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 4,
      title: 'Bridal Makeup',
      description: 'Elegant bridal makeup with a natural finish.',
      locationId: 2,
      imageUrl1: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1512496015851-a90fb38ba796?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1512496015851-a90fb38ba796?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600',
      serviceDate: '2026-01-12',
      tags: [{ id: 5, name: 'Makeup' }],
    },
    {
      id: 5,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 5,
      title: 'French Manicure',
      description: 'Classic French manicure.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      serviceDate: '2026-01-15',
      tags: [{ id: 6, name: 'Nails' }],
    },
    {
      id: 6,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 1,
      title: 'Beard Styling',
      description: 'Detailed beard shaping and styling.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      serviceDate: '2026-01-17',
      tags: [{ id: 7, name: 'Beard' }],
    },
    {
      id: 7,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 2,
      title: 'Textured Crop',
      description: 'Modern textured crop haircut.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      serviceDate: '2026-01-19',
      tags: [{ id: 3, name: 'Fade' }],
    },
    {
      id: 8,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 3,
      title: 'Copper Hair Color',
      description: 'Warm copper hair transformation.',
      locationId: 2,
      imageUrl1: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      serviceDate: '2026-01-21',
      tags: [{ id: 4, name: 'Color' }],
    },
    {
      id: 9,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 4,
      title: 'Evening Makeup',
      description: 'Glamorous evening makeup.',
      locationId: 2,
      imageUrl1: 'https://images.unsplash.com/photo-1512496015851-a90fb38ba796?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1512496015851-a90fb38ba796?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      serviceDate: '2026-01-23',
      tags: [{ id: 5, name: 'Makeup' }],
    },
    {
      id: 10,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 5,
      title: 'Gel Nails',
      description: 'Glossy nude gel nail design.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      serviceDate: '2026-01-25',
      tags: [{ id: 6, name: 'Nails' }],
    },
    {
      id: 11,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 1,
      title: 'Undercut',
      description: 'Sharp undercut with clean lines.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      serviceDate: '2026-02-01',
      tags: [{ id: 1, name: 'Haircut' }],
    },
    {
      id: 12,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 3,
      title: 'Blonde Highlights',
      description: 'Soft blonde highlights.',
      locationId: 2,
      imageUrl1: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      serviceDate: '2026-02-03',
      tags: [{ id: 4, name: 'Color' }],
    },
    {
      id: 13,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 5,
      title: 'Nail Art',
      description: 'Minimalist nail art design.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      serviceDate: '2026-02-05',
      tags: [{ id: 6, name: 'Nails' }],
    },
    {
      id: 14,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 4,
      title: 'Natural Makeup',
      description: 'Fresh everyday makeup.',
      locationId: 2,
      imageUrl1: 'https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1512496015851-a90fb38ba796?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1512496015851-a90fb38ba796?w=600',
      serviceDate: '2026-02-07',
      tags: [{ id: 5, name: 'Makeup' }],
    },
    {
      id: 15,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 2,
      title: 'Pompadour',
      description: 'Classic pompadour with modern styling.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      serviceDate: '2026-02-09',
      tags: [{ id: 1, name: 'Haircut' }],
    },
    {
      id: 16,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 3,
      title: 'Ombre Hair',
      description: 'Dark roots with light ends.',
      locationId: 2,
      imageUrl1: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      serviceDate: '2026-02-11',
      tags: [{ id: 4, name: 'Color' }],
    },
    {
      id: 17,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 5,
      title: 'Red Manicure',
      description: 'Classic glossy red manicure.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      serviceDate: '2026-02-13',
      tags: [{ id: 6, name: 'Nails' }],
    },
    {
      id: 18,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 4,
      title: 'Smokey Eyes',
      description: 'Dramatic smokey eye makeup.',
      locationId: 2,
      imageUrl1: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1512496015851-a90fb38ba796?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1512496015851-a90fb38ba796?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600',
      serviceDate: '2026-02-15',
      tags: [{ id: 5, name: 'Makeup' }],
    },
    {
      id: 19,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 1,
      title: 'Buzz Cut',
      description: 'Clean and precise buzz cut.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      serviceDate: '2026-02-17',
      tags: [{ id: 1, name: 'Haircut' }],
    },
    {
      id: 20,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 2,
      title: 'Skin Fade',
      description: 'High skin fade with sharp edges.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      serviceDate: '2026-02-19',
      tags: [{ id: 3, name: 'Fade' }],
    },
    {
      id: 21,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 3,
      title: 'Chocolate Brown',
      description: 'Rich chocolate brown hair color.',
      locationId: 2,
      imageUrl1: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      serviceDate: '2026-02-21',
      tags: [{ id: 4, name: 'Color' }],
    },
    {
      id: 22,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 5,
      title: 'Marble Nails',
      description: 'Elegant marble nail design.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      serviceDate: '2026-02-23',
      tags: [{ id: 6, name: 'Nails' }],
    },
    {
      id: 23,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 4,
      title: 'Soft Glam',
      description: 'Soft glam makeup for a special occasion.',
      locationId: 2,
      imageUrl1: 'https://images.unsplash.com/photo-1512496015851-a90fb38ba796?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1512496015851-a90fb38ba796?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      serviceDate: '2026-02-25',
      tags: [{ id: 5, name: 'Makeup' }],
    },
    {
      id: 24,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 1,
      title: 'Long Layered Hair',
      description: 'Layered haircut with natural movement.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      serviceDate: '2026-03-01',
      tags: [{ id: 1, name: 'Haircut' }],
    },
    {
      id: 25,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 2,
      title: 'Curly Fade',
      description: 'Fade haircut for naturally curly hair.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      serviceDate: '2026-03-03',
      tags: [{ id: 3, name: 'Fade' }],
    },
    {
      id: 26,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 3,
      title: 'Ash Blonde',
      description: 'Cool ash blonde color.',
      locationId: 2,
      imageUrl1: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1519699047748-de8e457a634e?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1524250502761-1ac6f2e30d43?w=600',
      serviceDate: '2026-03-05',
      tags: [{ id: 4, name: 'Color' }],
    },
    {
      id: 27,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 5,
      title: 'Pastel Nails',
      description: 'Pastel nail design for spring.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      serviceDate: '2026-03-07',
      tags: [{ id: 6, name: 'Nails' }],
    },
    {
      id: 28,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 4,
      title: 'Bridal Glam',
      description: 'Full bridal glam makeup.',
      locationId: 2,
      imageUrl1: 'https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1512496015851-a90fb38ba796?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1487412720507-e7ab37603c6f?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1512496015851-a90fb38ba796?w=600',
      serviceDate: '2026-03-09',
      tags: [{ id: 5, name: 'Makeup' }],
    },
    {
      id: 29,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 1,
      title: 'Classic Scissor Cut',
      description: 'Traditional scissor haircut.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1599351431202-1e0f0137899a?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600',
      serviceDate: '2026-03-11',
      tags: [{ id: 1, name: 'Haircut' }],
    },
    {
      id: 30,
      employeeId: 1,
      firstName: 'John',
      lastName: 'Smith',
      serviceId: 5,
      title: 'Luxury Nail Design',
      description: 'Luxury manicure with detailed nail art.',
      locationId: 1,
      imageUrl1: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl2: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl3: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl4: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      imageUrl5: 'https://images.unsplash.com/photo-1604654894610-df63bc536371?w=600',
      imageUrl6: 'https://images.unsplash.com/photo-1610992015732-2449b76344bc?w=600',
      serviceDate: '2026-03-13',
      tags: [{ id: 6, name: 'Nails' }],
    },
  ];
  // userId от URL: /portfolio/8004
  readonly userId = Number(this.route.snapshot.paramMap.get('id'));

  // employeeId на потребителя от URL
  employeeId: number | null = null;

  private loadedEmployeeId: number | null = null;

  get portfolio(): PortfolioItemDto[] {
    return this.store.portfolioItems();
  }

  get currentPage(): number {
    return this.store.currentPage();
  }

  get hasNextPage(): boolean {
    return this.store.hasNextPage();
  }

  onPageChange(page: number): void {
    if (this.employeeId === null) {
      return;
    }

    this.store.changePage(page, this.employeeId);
  }

  firstName: string = history.state?.firstName ?? '';
  lastName: string = history.state?.lastName ?? '';

  constructor() {
    if (!Number.isInteger(this.userId) || this.userId <= 0) {
      console.error('Invalid user ID in route.');
      return;
    }

    // Зареждаме служителя по userId от URL.
    this.employeeStore.loadEmployeeDetails(this.userId);

    // Изчакваме данните за конкретния служител.
    effect(() => {
      const employee = this.employeeStore.selectedEmployee();

      if (!employee || employee.userId !== this.userId) {
        return;
      }

      this.employeeId = employee.id;

      this.firstName = employee.firstName ?? this.firstName;
      this.lastName = employee.lastName ?? this.lastName;

      if (
        !Number.isInteger(employee.id) ||
        employee.id <= 0 ||
        this.loadedEmployeeId === employee.id
      ) {
        return;
      }

      this.loadedEmployeeId = employee.id;

      // Зареждаме портфолиото на намерения служител.
      this.store.loadPortfolioItems(employee.id);
    });
  }

  ngOnInit(): void {
    if (!Number.isInteger(this.userId) || this.userId <= 0) {
      console.error('Invalid user ID in route.');
    }
  }

  private getStoredId(key: string): number | null {
    const id = this.storage.get<number>(key);

    return id !== null && Number.isInteger(Number(id)) && Number(id) > 0 ? Number(id) : null;
  }

  get currentUserId(): number | null {
    return this.getStoredId(this.currentUserIdKey);
  }

  get currentEmployeeId(): number | null {
    return this.getStoredId(this.currentEmployeeIdKey);
  }

  get isOwnProfile(): boolean {
    return (
      this.currentUserId !== null &&
      Number.isInteger(this.userId) &&
      this.currentUserId === this.userId
    );
  }

  get canManagePortfolio(): boolean {
    return (
      this.isOwnProfile &&
      this.employeeId !== null &&
      this.currentEmployeeId !== null &&
      this.employeeId === this.currentEmployeeId
    );
  }

  // Gallery state
  isGalleryOpen = false;
  galleryImages: string[] = [];
  activeImageIndex = 0;
  galleryTitle = '';

  readonly galleryModalConfig: ModalConfig = {
    size: 'xl',
    background: 'transparent',
    color: '#fff',
    padding: '0',
    borderRadius: '0',
    maxWidth: '100vw',
    maxHeight: '100vh',
    closeOnBackdrop: true,
    showCloseButton: true,
    customClass: 'portfolio-gallery-modal',
  };

  // Edit modal state
  isEditModalOpen = false;
  isSaving = false;
  editingItem: PortfolioItemDto | null = null;

  editForm: FormGroup = this.fb.group({
    title: ['', Validators.required],
    description: [''],
    serviceId: [null],
    locationId: [null, Validators.required],
    serviceDate: [''],
    imageUrl1: ['', Validators.required],
    imageUrl2: [''],
    imageUrl3: [''],
    imageUrl4: [''],
    imageUrl5: [''],
    imageUrl6: [''],
  });

  readonly editModalConfig: ModalConfig = {
    size: 'md',
    closeOnBackdrop: false,
    showCloseButton: true,
    customClass: 'portfolio-edit-modal',
    maxWidth: '500px',
  };

  getImages(item: PortfolioItemDto): string[] {
    return [
      item.imageUrl1,
      item.imageUrl2,
      item.imageUrl3,
      item.imageUrl4,
      item.imageUrl5,
      item.imageUrl6,
    ].filter((image): image is string => !!image);
  }

  deletePortfolioItem(item: PortfolioItemDto): void {
    if (!this.canManagePortfolio || this.isSaving) {
      return;
    }

    const employeeId = this.employeeId;

    if (employeeId === null) {
      window.alert('Employee information is not available.');
      return;
    }

    const confirmed = window.confirm(`Are you sure you want to delete "${item.title}"?`);

    if (!confirmed) {
      return;
    }

    // Извикването към Store за изтриване трябва да използва
    // точната структура на DeletePortfolioItemRequest.
    console.log('Delete portfolio item:', {
      employeeId,
      portfolioItemId: item.id,
    });
  }

  openGallery(item: PortfolioItemDto, imageIndex: number): void {
    this.galleryImages = this.getImages(item);

    if (this.galleryImages.length === 0) {
      return;
    }

    this.activeImageIndex = imageIndex;
    this.galleryTitle = item.title;
    this.isGalleryOpen = true;
  }

  nextImage(): void {
    if (this.galleryImages.length <= 1) {
      return;
    }

    this.activeImageIndex = (this.activeImageIndex + 1) % this.galleryImages.length;
  }

  previousImage(): void {
    if (this.galleryImages.length <= 1) {
      return;
    }

    this.activeImageIndex =
      (this.activeImageIndex - 1 + this.galleryImages.length) % this.galleryImages.length;
  }

  closeGallery(): void {
    this.isGalleryOpen = false;
    this.galleryImages = [];
    this.activeImageIndex = 0;
  }

  openEditModal(item: PortfolioItemDto): void {
    if (!this.canManagePortfolio) {
      return;
    }

    this.editingItem = item;

    this.editForm.patchValue({
      title: item.title,
      description: item.description,
      serviceId: item.serviceId,
      locationId: item.locationId,
      serviceDate: item.serviceDate
        ? new Date(item.serviceDate).toISOString().substring(0, 10)
        : '',
      imageUrl1: item.imageUrl1,
      imageUrl2: item.imageUrl2,
      imageUrl3: item.imageUrl3,
      imageUrl4: item.imageUrl4,
      imageUrl5: item.imageUrl5,
      imageUrl6: item.imageUrl6,
    });

    this.isEditModalOpen = true;
  }

  closeEditModal(): void {
    if (this.isSaving) {
      return;
    }

    this.isEditModalOpen = false;
    this.editingItem = null;
    this.editForm.reset();
  }

  submitEdit(): void {
    console.log('SUBMIT CLICKED');

    if (!this.canManagePortfolio || !this.editingItem || !this.employeeId) {
      console.error('Cannot edit portfolio item:', {
        canManagePortfolio: this.canManagePortfolio,
        editingItem: this.editingItem,
        employeeId: this.employeeId,
      });
      return;
    }

    if (this.editForm.invalid) {
      this.editForm.markAllAsTouched();
      return;
    }

    const employeeId = this.employeeId;
    const itemId = this.editingItem.id;
    const formValue = this.editForm.getRawValue();

    const request = {
      id: itemId,
      employeeId,
      serviceId: formValue.serviceId,
      title: formValue.title,
      description: formValue.description,
      locationId: formValue.locationId,
      serviceDate: formValue.serviceDate || null,
      imageUrl1: formValue.imageUrl1,
      imageUrl2: formValue.imageUrl2 || null,
      imageUrl3: formValue.imageUrl3 || null,
      imageUrl4: formValue.imageUrl4 || null,
      imageUrl5: formValue.imageUrl5 || null,
      imageUrl6: formValue.imageUrl6 || null,
    };

    console.log('EDIT REQUEST:', request);
    console.log('EMPLOYEE ID:', employeeId);

    this.isSaving = true;

    this.store.editPortfolioItem(request as EditPortfolioItemRequest, employeeId, () => {
      this.isSaving = false;
      this.isEditModalOpen = false;
      this.editingItem = null;
      this.editForm.reset();
    });
  }

  @HostListener('document:keydown', ['$event'])
  handleKeyboard(event: KeyboardEvent): void {
    if (!this.isGalleryOpen) {
      return;
    }

    switch (event.key) {
      case 'ArrowRight':
        event.preventDefault();
        this.nextImage();
        break;

      case 'ArrowLeft':
        event.preventDefault();
        this.previousImage();
        break;

      case 'Escape':
        this.closeGallery();
        break;
    }
  }

  goBack(): void {
    window.history.back();
  }
}
