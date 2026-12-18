import { Injectable, inject, signal } from '@angular/core';
import { GetLocationsUseCase } from '../../application/use-cases/location-management/get-locations.use-case';
import { LocationDto } from '../../infrastructure/api/dtos/location-management.dto';
import { CreateLocationUseCase } from '../../application/use-cases/location-management/create-location.use-case';
import { UpdateLocationUseCase } from '../../application/use-cases/location-management/update-location.use-case';
import { DeleteLocationUseCase } from '../../application/use-cases/location-management/delete-location.use-case';
import {
  CreateLocationRequest,
  UpdateLocationRequest,
} from '../../domain/models/location-management.model';

@Injectable({
  providedIn: 'root',
})
export class LocationManagementStore {
  private readonly getLocationsUseCase = inject(GetLocationsUseCase);
  private readonly createLocationUseCase = inject(CreateLocationUseCase);
  private readonly updateLocationUseCase = inject(UpdateLocationUseCase);
  private readonly deleteLocationUseCase = inject(DeleteLocationUseCase);

  locations = signal<LocationDto[]>([]);

  currentPage = signal(1);
  pageSize = signal(10);
  totalCount = signal(0);
  totalPages = signal(0);
  hasNextPage = signal(false);

  search = signal('');
  isLoading = signal(false);
  error = signal<string | null>(null);

  loadLocations(): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.getLocationsUseCase
      .execute({
        page: this.currentPage(),
        pageSize: this.pageSize(),
        search: this.search(),
      })
      .subscribe({
        next: (result) => {
          if (!result.succeeded || !result.data) {
            this.error.set('Error loading locations.');
            this.isLoading.set(false);
            return;
          }

          const response = result.data;

          this.locations.set(response.data);
          this.hasNextPage.set(response.hasNextPage);

          this.totalCount.set(response.data.length + (response.hasNextPage ? 1 : 0));
          this.totalPages.set(response.hasNextPage ? response.page + 1 : response.page);
          this.isLoading.set(false);
        },
        error: () => {
          this.error.set('Error loading locations.');
          this.isLoading.set(false);
        },
      });
  }

  changePage(page: number): void {
    this.currentPage.set(page);
    this.loadLocations();
  }

  setSearch(search: string): void {
    this.search.set(search);
    this.currentPage.set(1);
    this.loadLocations();
  }

  createLocation(request: CreateLocationRequest): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.createLocationUseCase.execute(request).subscribe({
      next: (result) => {
        if (!result.succeeded) {
          this.error.set('Error creating location.');
          this.isLoading.set(false);
          return;
        }

        this.loadLocations();
      },
      error: () => {
        this.error.set('Error creating location.');
        this.isLoading.set(false);
      },
    });
  }

  updateLocation(id: number, request: UpdateLocationRequest): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.updateLocationUseCase.execute(id, request).subscribe({
      next: (result) => {
        if (!result.succeeded) {
          this.error.set('Error updating location.');
          this.isLoading.set(false);
          return;
        }

        this.loadLocations();
      },
      error: () => {
        this.error.set('Error updating location.');
        this.isLoading.set(false);
      },
    });
  }

  deleteLocation(id: number): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.deleteLocationUseCase.execute(id).subscribe({
      next: (result) => {
        if (!result.succeeded) {
          this.error.set('Error deleting location.');
          this.isLoading.set(false);
          return;
        }

        if (this.locations().length === 1 && this.currentPage() > 1) {
          this.currentPage.update((page) => page - 1);
        }

        this.loadLocations();
      },
      error: () => {
        this.error.set('Error deleting location.');
        this.isLoading.set(false);
      },
    });
  }
}
