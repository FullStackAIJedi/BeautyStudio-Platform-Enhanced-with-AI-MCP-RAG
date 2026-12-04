namespace Salon.Infrastructure.Persistence.Repositories
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.EntityFrameworkCore;

    using AutoMapper; 

    using global::Salon.Application.Services;
    using global::Salon.Application.Services.Queries.Details;
    using global::Salon.Domain.Factories.EmployeeService;
    using global::Salon.Domain.Models.Services;
    using global::Salon.Infrastructure.Persistence.Common;
 
    using SharedKernel.Models;
    using SharedKernel.Results;   

    internal class ServiceRepository : DataRepository<SalonDbContext, Service>, IServiceRepository
    {
        private readonly IMapper mapper;
        public ServiceRepository(SalonDbContext db, IMapper mapper) : base(db)
        {
            this.mapper = mapper; 
        }

        public async Task<Result<Service>> Find(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var service = await this.All().FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
                return service is null
                    ? Result<Service>.Failure(Error.NotFound("Service.NotFound", "Service not found."))
                    : Result<Service>.Success(service);
            }
            catch (Exception ex)
            {
                return Result<Service>.Failure(Error.Failure("Service.RetrievalFailed", "An error occurred while retrieving the service."));
            }
        }

        public async Task<Result> Delete(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var service = await this.Data.Services.FindAsync(new object[] { id }, cancellationToken);
                if (service == null)
                    return Result.Failure(Error.NotFound("Service.NotFound", "Service not found."));

                this.Data.Services.Remove(service);
                await this.Data.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(Error.Failure("Service.DeletionFailed", "An error occurred while deleting the service."));
            }
        }

        public async Task Save(Service service, CancellationToken cancellationToken = default)
        {
            if (service.Id == 0) this.Data.Services.Add(service);
            else this.Data.Services.Update(service);

            await this.Data.SaveChangesAsync(cancellationToken);
        }

        public async Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(
            Specification<Service> specification,
            int skip = 0,
            int take = int.MaxValue,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var listings = await this.mapper
                    .ProjectTo<TOutputModel>(this.All().Where(specification))
                    .Skip(skip)
                    .Take(take)
                    .ToListAsync(cancellationToken);

                return Result<IEnumerable<TOutputModel>>.Success(listings);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<TOutputModel>>.Failure(Error.Failure("Service.ListingsFailed", "An error occurred while retrieving listings."));
            }
        }

        public async Task<Result<ServiceDetailsOutputModel>> GetDetails(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var details = await this.mapper
                    .ProjectTo<ServiceDetailsOutputModel>(this.All().Where(s => s.Id == id))
                    .FirstOrDefaultAsync(cancellationToken);

                return details is null
                    ? Result<ServiceDetailsOutputModel>.Failure(Error.NotFound("Service.NotFound", "Service details not found."))
                    : Result<ServiceDetailsOutputModel>.Success(details);
            }
            catch (Exception ex)
            {
                return Result<ServiceDetailsOutputModel>.Failure(Error.Failure("Service.DetailsFailed", "An error occurred while retrieving service details."));
            }
        }

        public async Task<Result<int>> Total(Specification<Service> specification, CancellationToken cancellationToken = default)
        {
            try
            {
                var total = await this.All().Where(specification).CountAsync(cancellationToken);
                return Result<int>.Success(total);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure(Error.Failure("Service.CountFailed", "An error occurred while counting services."));
            }
        } 

        public async Task<Result> AssignEmployeesToService(int serviceId, List<int> employeeIds, CancellationToken cancellationToken)
        {
            try
            {
                var existing = await this.Data.EmployeeServices.Where(es => es.ServiceId == serviceId).ToListAsync(cancellationToken);
                this.Data.EmployeeServices.RemoveRange(existing);
                 
                var newEntities = employeeIds
                    .Select(empId => 
                        new EmployeeServiceFactory()
                            .WithEmployeeId(empId)
                            .WithServiceId(serviceId)
                            .Build())
                    .ToList();
                this.Data.EmployeeServices.AddRange(newEntities);

                await this.Data.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(Error.Failure("Service.AssignmentFailed", "An error occurred while assigning employees."));
            }
        }
    }
}
