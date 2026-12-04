namespace Salon.Infrastructure.Persistence.Repositories
{
    using AutoMapper;
    
    using global::Salon.Application.Portfolio;
    using global::Salon.Application.Portfolio.Queries.Details;
    using global::Salon.Domain.Models.Portfolio;
    using global::Salon.Infrastructure.Persistence.Common;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
 
    using SharedKernel.Models;
    using SharedKernel.Results;
 
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    internal class PortfolioRepository : DataRepository<SalonDbContext, PortfolioItem>, IPortfolioRepository
    {
        private readonly IMapper mapper; 

        public PortfolioRepository(SalonDbContext db, IMapper mapper, ILogger<PortfolioRepository> logger) : base(db)
        {
            this.mapper = mapper; 
        }

        public async Task<Result<PortfolioItem>> Find(int id, CancellationToken cancellationToken = default)
        {
            var item = await this.All().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            return item is null ? Result<PortfolioItem>.Failure(Error.NotFound("Portfolio.NotFound", "Portfolio item not found.")) : Result<PortfolioItem>.Success(item);
        }

        public async Task Save(PortfolioItem item, CancellationToken cancellationToken = default)
        {
            if (item.Id == 0) this.Data.PortfolioItems.Add(item);
            else this.Data.PortfolioItems.Update(item);
            await this.Data.SaveChangesAsync(cancellationToken);
        }

        public async Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(Specification<PortfolioItem> specification, int skip = 0, int take = int.MaxValue, CancellationToken cancellationToken = default)
        {
            var listings = await this.mapper.ProjectTo<TOutputModel>(this.All().Where(specification)).Skip(skip).Take(take).ToListAsync(cancellationToken);
            return Result<IEnumerable<TOutputModel>>.Success(listings);
        }

        public async Task<Result<PortfolioDetailsOutputModel>> GetDetails(int id, CancellationToken cancellationToken = default)
        {
            var details = await this.mapper.ProjectTo<PortfolioDetailsOutputModel>(this.All().Where(p => p.Id == id)).FirstOrDefaultAsync(cancellationToken);
            return details is null ? Result<PortfolioDetailsOutputModel>.Failure(Error.NotFound("Portfolio.NotFound", "Portfolio details not found.")) : Result<PortfolioDetailsOutputModel>.Success(details);
        }

        public async Task<Result<int>> Total(Specification<PortfolioItem> specification, CancellationToken cancellationToken = default)
            => Result<int>.Success(await this.All().Where(specification).CountAsync(cancellationToken));
    }
}
