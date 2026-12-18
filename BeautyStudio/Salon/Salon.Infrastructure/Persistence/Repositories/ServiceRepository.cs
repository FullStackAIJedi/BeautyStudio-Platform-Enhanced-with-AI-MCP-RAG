namespace Salon.Infrastructure.Persistence.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.EntityFrameworkCore;

    using AutoMapper;

    using global::Salon.Domain.Factories.EmployeeService;
    using global::Salon.Domain.Models.Services;

    using global::Salon.Application.Services;
    using global::Salon.Application.Services.Queries.Details;
    using global::Salon.Application.Services.Queries.GetServices;

    using global::Salon.Infrastructure.Persistence.Common;
  
    using SharedKernel.Models;
    using SharedKernel.Results;
    using global::Salon.Domain.Models.Locations;

    internal class ServiceRepository 
        : DataRepository<SalonDbContext, Service>, IServiceRepository
    {
        private readonly IMapper mapper;
        public ServiceRepository(
            SalonDbContext db, 
            IMapper mapper) : base(db)
        {
            this.mapper = mapper; 
        }

        public async Task<ServicesOutputModel>
            GetServices(
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken)
        { 
            var query = Data.Services
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c => c.Name.Contains(search));

            var rows = await query
                .OrderBy(c => c.Name)
                .ThenBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize + 1)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.CategoryId,
                    CategoryName = c.Category.Name,
                    IsAvailable = c.IsActive,
                    FirstLocationService = c.LocationServices
                        .OrderBy(ls => ls.Id)
                        .Select(ls => new
                        {
                            ls.Price,
                            ls.DurationMinutes,
                            ls.IsAvailable,
                            ls.LocationId,
                            Location = new
                            { 
                                ls.Location.Name,
                                ls.Location.Address,
                                ls.Location.City,
                                ls.Location.Country,
                                ls.Location.Phone,
                                ls.Location.TimeZone,
                                ls.Location.WorkingHours,
                                ls.Location.IsAvailable,
                                ls.Location.CreatedAt,
                                ls.Location.UpdatedAt
                            }
                        })
                        .FirstOrDefault()
                })
                .ToListAsync(cancellationToken);

            var services = rows.Select(x =>
            {
                var ls = x.FirstLocationService;
                var loc = ls?.Location;

                return new ServiceOutputModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    CategoryId = x.CategoryId,
                    CategoryName = x.CategoryName,
                    IsAvailable = x.IsAvailable,

                    Price = ls.Price,
                    DurationMinutes = ls.DurationMinutes,
                    LocationId = ls?.LocationId ?? 0,
                    LocationName = loc?.Name ?? string.Empty,
                    LocationAddress = loc?.Address ?? string.Empty,
                    LocationCity = loc?.City ?? string.Empty,
                    LocationCountry = loc?.Country ?? string.Empty,
                    LocationPhone = loc?.Phone ?? string.Empty,
                    LocationTimeZone = loc?.TimeZone ?? string.Empty,
                    LocationWorkingHours = loc?.WorkingHours ?? string.Empty,
                    LocationIsAvailable = loc?.IsAvailable ?? false,
                    LocationCreatedAt = loc.CreatedAt,
                    LocationUpdatedAt = loc?.UpdatedAt,
                };
            }).ToList();

            var hasNextPage = services.Count > pageSize; 
            if (hasNextPage)
                services.RemoveAt(services.Count - 1); 

            return new ServicesOutputModel(
                services,
                page,
                pageSize,
                hasNextPage);
        }

        public async Task<Result<LocationService>> FindLocationService(
            int serviceId,
            int locationId,
            CancellationToken cancellationToken = default)
        {
            var locationService = await Data.LocationServices
                .FirstOrDefaultAsync(
                    ls => ls.ServiceId == serviceId &&
                          ls.LocationId == locationId,
                    cancellationToken);

            return locationService is null
                ? Result<LocationService>.Failure(
                    Error.NotFound(
                        "LocationService.NotFound",
                        "Location service not found."))
                : Result<LocationService>.Success(locationService);
        }

        public async Task<Result<Service>> Find(
            int id, CancellationToken 
            cancellationToken = default)
        {
            try
            {
                var service = await this.All()
                    .FirstOrDefaultAsync(s => 
                        s.Id == id, cancellationToken);

                return service is null
                    ? Result<Service>.Failure(
                        Error.NotFound("Service.NotFound", 
                            "Service not found."))
                    : Result<Service>.Success(service);
            }
            catch (Exception ex)
            {
                return Result<Service>.Failure(
                    Error.Failure("Service.RetrievalFailed", 
                        "An error occurred while retrieving the service."));
            }
        }

        public async Task<Result<Service>> FindForEdit(
            int id,
            CancellationToken cancellationToken = default)
        {
            var service = await Data.Services
                .Include(s => s.LocationServices)
                .FirstOrDefaultAsync(s =>
                    s.Id == id, cancellationToken);

            return service is null
                ? Result<Service>.Failure(
                    Error.NotFound("Service.NotFound",
                        "Service not found."))
                : Result<Service>.Success(service);
        }

        public async Task<Result> Delete(
            int id, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                var service = await Data.Services
                    .FindAsync(new object[] { id }, cancellationToken);
               
                if (service == null)
                    return Result.Failure(
                        Error.NotFound("Service.NotFound", 
                        "Service not found."));

                Data.Services.Remove(service);
                await Data.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(
                    Error.Failure("Service.DeletionFailed", 
                    "An error occurred while deleting the service."));
            }
        }
          
        public async Task<Result<IEnumerable<TOutputModel>>> 
            GetListings<TOutputModel>(
                Specification<Service> specification,
                int skip = 0,
                int take = int.MaxValue,
                CancellationToken cancellationToken = default)
        {
            try
            {
                var listings = await mapper
                    .ProjectTo<TOutputModel>(
                    All()
                    .Where(specification))
                    .Skip(skip)
                    .Take(take)
                    .ToListAsync(cancellationToken);

                return Result<IEnumerable<TOutputModel>>.Success(listings);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<TOutputModel>>.Failure(
                    Error.Failure("Service.ListingsFailed", 
                    "An error occurred while retrieving listings."));
            }
        }

        public async Task<Result<ServiceDetailsOutputModel>> GetDetails(
            int id, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                var details = await this.mapper
                    .ProjectTo<ServiceDetailsOutputModel>(All().Where(s => s.Id == id))
                    .FirstOrDefaultAsync(cancellationToken);

                return details is null
                    ? Result<ServiceDetailsOutputModel>.Failure(
                        Error.NotFound("Service.NotFound", 
                        "Service details not found."))
                    : Result<ServiceDetailsOutputModel>.Success(details);
            }
            catch (Exception ex)
            {
                return Result<ServiceDetailsOutputModel>.Failure(
                    Error.Failure("Service.DetailsFailed", 
                    "An error occurred while retrieving service details."));
            }
        }

        public async Task<Result<int>> Total(
            Specification<Service> specification, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                var total = await All()
                    .Where(specification)
                    .CountAsync(cancellationToken);

                return Result<int>.Success(total);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure(
                    Error.Failure("Service.CountFailed", 
                    "An error occurred while counting services."));
            }
        } 

        public async Task<Result> AssignEmployeesToService(
            int serviceId, 
            List<int> employeeIds, 
            CancellationToken cancellationToken)
        {
            //Delete old EmployeeIds before saving new - to prevent multiple assignments
            var existing = await Data.EmployeeServices
                .Where(es => es.ServiceId == serviceId
                 && employeeIds.Contains(es.EmployeeId))
                .ToListAsync(cancellationToken);
             
            if (existing.Any()) 
                Data.EmployeeServices.RemoveRange(existing);

            //saving new employeeIds
            var newEntities = employeeIds
            .Select(empId => new EmployeeServiceFactory()
                .WithEmployeeId(empId)
                .WithServiceId(serviceId)
                .Build())
            .ToList();

            Data.EmployeeServices.AddRange(newEntities);

            var affectedRows = await Data.SaveChangesAsync(cancellationToken);

            return affectedRows > 0
                ? Result.Success()
                : Result.Failure(Error.Failure(
                    "Service.AssignmentFailed",
                    "An error occurred while assigning employees."));
        }

        public async Task<Result<List<int>>> 
            GetValidEmployeeIdsForService(
                int serviceId,
                List<int> employeeIds,
                CancellationToken cancellationToken)
        {
            if (employeeIds.Count == 0)
                return Result<List<int>>.Success(new List<int>());

            var distinctIds = employeeIds.Distinct().ToList();

            var serviceLocationIds = await Data.LocationServices
                .AsNoTracking()
                .Where(ls => ls.ServiceId == serviceId)
                .Select(ls => ls.LocationId)
                .ToListAsync(cancellationToken);

            if (serviceLocationIds.Count == 0)
                return Result<List<int>>.Failure(Error.NotFound(
                    "Service.LocationNotFound",
                    "Service is not assigned to any location."));
             
            var validIds = await Data.Employees
                .AsNoTracking()
                .Where(e => distinctIds.Contains(e.Id)
                         && serviceLocationIds.Contains(e.LocationId))
                .Select(e => e.Id)
                .ToListAsync(cancellationToken);

            return Result<List<int>>.Success(validIds);
        }
    }
}
