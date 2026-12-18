namespace Salon.Infrastructure.Persistence.Repositories
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.EntityFrameworkCore;

    using AutoMapper;
 
    using global::Salon.Application.Clients;
    using global::Salon.Application.Clients.Queries.Details;
    using global::Salon.Domain.Models.Clients;
    using global::Salon.Infrastructure.Persistence.Common;
 
    using SharedKernel.Models;
    using SharedKernel.Results;

    internal class ClientRepository : 
        DataRepository<SalonDbContext, Client>, IClientRepository
    {
        private readonly IMapper mapper;
        public ClientRepository(SalonDbContext db, IMapper mapper) : base(db) 
            => this.mapper = mapper;
       
        public async Task<Result<Client>> Find(
            int id, 
            CancellationToken cancellationToken = default)
        {
            var client = await All()
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            return client is null ? 
                Result<Client>.Failure(
                    Error.NotFound("Client.NotFound", "Client not found.")) : 
                Result<Client>.Success(client);
        }

        public async Task<Result<Client>> FindByUserId(
            int userId, 
            CancellationToken cancellationToken = default)
        {
            var client = await All()
                .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

            return client is null ? 
                Result<Client>.Failure(Error.NotFound("Client.NotFound", "Client not found.")) : 
                Result<Client>.Success(client);
        }

        public async Task Save(
            Client client, 
            CancellationToken cancellationToken = default)
        {
            if (client.Id == 0) this.Data.Clients.Add(client);
            else this.Data.Clients.Update(client);
            await this.Data.SaveChangesAsync(cancellationToken);
        }

        public async Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(
            Specification<Client> specification, 
            int skip = 0, 
            int take = int.MaxValue, 
            CancellationToken cancellationToken = default)
        {
            var listings = await this.mapper.ProjectTo<TOutputModel>(
                All()
                .Where(specification))
                .Skip(skip).Take(take)
                .ToListAsync(cancellationToken);

            return Result<IEnumerable<TOutputModel>>.Success(listings);
        }

        public async Task<Result<ClientDetailsOutputModel>> GetDetails(
            int id, CancellationToken 
            cancellationToken = default)
        {
            var details = await this.mapper.ProjectTo<ClientDetailsOutputModel>(
                this.All()
                .Where(c => c.Id == id))
                .FirstOrDefaultAsync(cancellationToken);

            return details is null ? 
                Result<ClientDetailsOutputModel>.Failure(
                    Error.NotFound("Client.NotFound", "Client details not found.")) : 
                    Result<ClientDetailsOutputModel>.Success(details);
        }

        public async Task<Result<int>> Total(
            Specification<Client> specification, 
            CancellationToken cancellationToken = default)
            => Result<int>.Success(await All()
                .Where(specification)
                .CountAsync(cancellationToken));

        public async Task<Result> Delete(
            int id, 
            CancellationToken cancellationToken = default)
        {
            var client = 
                await this.Data.Clients
                .FindAsync(new object[] { id }, cancellationToken);

            if (client == null)
                return Result.Failure(Error.NotFound(
                    "Client.NotFound", 
                    "Client not found."));

            Data.Clients.Remove(client);
            await Data.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
