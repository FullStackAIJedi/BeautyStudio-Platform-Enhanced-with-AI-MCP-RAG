namespace Salon.Application.Services
{
    using Salon.Domain.Models.Services;  
    using Salon.Application.Services.Queries.Details;
 
    using SharedKernel.Models;
    using SharedKernel.Results;

    public interface IServiceRepository
    {
        Task<Result<Service>> Find(
            int id, 
            CancellationToken cancellationToken = default);

        Task<Result> Delete(
            int id, 
            CancellationToken cancellationToken = default);

        Task Save(
            Service service, 
            CancellationToken cancellationToken = default);

        Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(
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