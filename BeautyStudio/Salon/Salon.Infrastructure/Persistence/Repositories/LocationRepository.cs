namespace Salon.Infrastructure.Persistence.Repositories
{
    using AutoMapper;
    using global::Salon.Application.Locations;
    using global::Salon.Application.Locations.Queries.Details;
    using global::Salon.Domain.Models.Locations;
    using global::Salon.Infrastructure.Persistence.Common;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging; 
    using SharedKernel.Models;
    using SharedKernel.Results;

    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    internal class LocationRepository : DataRepository<SalonDbContext, Location>, ILocationRepository
    {
        private readonly IMapper mapper; 

        public LocationRepository(SalonDbContext db, IMapper mapper) : base(db)
        {
            this.mapper = mapper;
        }

        public async Task<Result<Location>> Find(int id, CancellationToken cancellationToken = default)
        {
            var location = await this.All().FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
            return location is null ? Result<Location>.Failure(Error.NotFound("Location.NotFound", "Location not found.")) : Result<Location>.Success(location);
        }

        public async Task Save(Location location, CancellationToken cancellationToken = default)
        {
            if (location.Id == 0) this.Data.Locations.Add(location);
            else this.Data.Locations.Update(location);
            await this.Data.SaveChangesAsync(cancellationToken);
        }

        public async Task<Result> Delete(int id, CancellationToken cancellationToken = default)
        {
            var location = await this.Data.Locations.FindAsync(new object[] { id }, cancellationToken);
            if (location == null) return Result.Failure(Error.NotFound("Location.NotFound", "Location not found."));
            this.Data.Locations.Remove(location);
            await this.Data.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        public async Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(Specification<Location> specification, int skip = 0, int take = int.MaxValue, CancellationToken cancellationToken = default)
        {
            var listings = await this.mapper.ProjectTo<TOutputModel>(this.All().Where(specification)).Skip(skip).Take(take).ToListAsync(cancellationToken);
            return Result<IEnumerable<TOutputModel>>.Success(listings);
        }

        public async Task<Result<LocationDetailsOutputModel>> GetDetails(int id, CancellationToken cancellationToken = default)
        {
            var details = await this.mapper.ProjectTo<LocationDetailsOutputModel>(this.All().Where(l => l.Id == id)).FirstOrDefaultAsync(cancellationToken);
            return details is null ? Result<LocationDetailsOutputModel>.Failure(Error.NotFound("Location.NotFound", "Location details not found.")) : Result<LocationDetailsOutputModel>.Success(details);
        }

        public async Task<Result<int>> Total(Specification<Location> specification, CancellationToken cancellationToken = default)
            => Result<int>.Success(await this.All().Where(specification).CountAsync(cancellationToken));
    }
}