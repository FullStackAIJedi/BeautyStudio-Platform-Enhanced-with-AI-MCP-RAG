namespace Salon.Application.Clients
{ 
    using Salon.Application.Clients.Queries.Details;
    using Salon.Domain.Models.Clients;

    using SharedKernel.Models;
    using SharedKernel.Results;

    public interface IClientRepository
    {
        Task<Result<Client>> Find(int id, CancellationToken cancellationToken = default);
        Task<Result<Client>> FindByUserId(int userId, CancellationToken cancellationToken = default);
        Task Save(Client client, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(Specification<Client> specification, int skip = 0, int take = int.MaxValue, CancellationToken cancellationToken = default);
        Task<Result<ClientDetailsOutputModel>> GetDetails(int id, CancellationToken cancellationToken = default);
        Task<Result<int>> Total(Specification<Client> specification, CancellationToken cancellationToken = default);
        Task<Result> Delete(int id, CancellationToken cancellationToken = default);
    }
}
