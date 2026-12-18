namespace Salon.Application.Services
{
    using Salon.Application.Services.Queries.Details;
    using Salon.Application.Services.Queries.GetServices;
    using Salon.Domain.Models.Locations;
    using Salon.Domain.Models.Services;  
 
    using SharedKernel.Models;
    using SharedKernel.Results;

    public interface IServiceRepository
    {
        Task<ServicesOutputModel> GetServices(
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken);

        Task<Result<List<int>>>
            GetValidEmployeeIdsForService(
                int serviceId,
                List<int> employeeIds,
                CancellationToken cancellationToken);

        Task<Result<Service>> Find(
            int id, 
            CancellationToken cancellationToken = default);

        Task<Result<Service>> FindForEdit(
            int id,
            CancellationToken cancellationToken = default);

        Task<Result<LocationService>> FindLocationService(
            int serviceId,
            int locationId,
            CancellationToken cancellationToken = default);

        Task<Result> Delete(
            int id, 
            CancellationToken cancellationToken = default);

        Task Save(
            Service service, 
            CancellationToken cancellationToken = default);

        Task<Result<IEnumerable<TOutputModel>>> 
            GetListings<TOutputModel>(
            Specification<Service> specification,
            int skip = 0,
            int take = int.MaxValue,
            CancellationToken cancellationToken = default);

        Task<Result<ServiceDetailsOutputModel>> GetDetails(
            int id, 
            CancellationToken cancellationToken = default);

        Task<Result<int>> Total(
            Specification<Service> specification, 
            CancellationToken cancellationToken = default); 

        Task<Result> AssignEmployeesToService(
            int serviceId, 
            List<int> employeeIds, 
            CancellationToken cancellationToken);
    }
}