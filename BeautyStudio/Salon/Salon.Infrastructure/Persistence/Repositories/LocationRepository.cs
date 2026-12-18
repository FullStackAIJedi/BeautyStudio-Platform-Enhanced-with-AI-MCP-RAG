namespace Salon.Infrastructure.Persistence.Repositories
{
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Collections.Generic;

    using Microsoft.EntityFrameworkCore;

    using AutoMapper;

    using global::Salon.Domain.Models.Locations;
    using global::Salon.Application.Locations;
    using global::Salon.Application.Locations.Queries.Details;
    using global::Salon.Application.Locations.Queries.GetLocations;
    using global::Salon.Infrastructure.Persistence.Common;

    using SharedKernel.Models;
    using SharedKernel.Results;
  
    internal class LocationRepository 
        : DataRepository<SalonDbContext, Location>, ILocationRepository
    {
        private readonly IMapper mapper; 
        public LocationRepository(
            SalonDbContext db, 
            IMapper mapper) : base(db)
        {
            this.mapper = mapper;
        }

        public async Task<LocationsOutputModel>
            GetLocations(
                int page,
                int pageSize,
                string? search,
                CancellationToken cancellationToken)
        {
            var query = Data.Locations
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.Name.Contains(search) ||
                    c.City.Contains(search) ||
                    c.Country.Contains(search));
            }

            var locations = await query
                .OrderBy(c => c.Name)
                .ThenBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize + 1)
                .Select(c => new LocationOutputModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Address = c.Address,
                    City = c.City,
                    Country = c.Country,
                    Phone = c.Phone,
                    TimeZone = c.TimeZone,
                    WorkingHours = c.WorkingHours,
                    IsAvailable = c.IsAvailable,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt ?? c.CreatedAt

                })
                .ToListAsync(cancellationToken);

            var hasNextPage = locations.Count > pageSize;

            if (hasNextPage)
                locations.RemoveAt(locations.Count - 1);
             
            return new LocationsOutputModel(
                locations,
                page,
                pageSize,
                hasNextPage);
        }

        public async Task<Result<Location>> Find(
            int id, 
            CancellationToken cancellationToken = default)
        {
            var location = await All()
                .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
            return location is null ? 
                Result<Location>.Failure(
                    Error.NotFound("Location.NotFound", 
                        "Location not found.")) 
                : Result<Location>.Success(location);
        }

        //public async Task Save(
        //    Location location,
        //    CancellationToken cancellationToken = default)
        //{
        //    if (location.Id == 0)
        //        Data.Locations.Add(location);
        //    else
        //        Data.Locations.Update(location);

        //    await Data.SaveChangesAsync(cancellationToken);
        //}

        public async Task<Result> Delete(
            int id, 
            CancellationToken cancellationToken = default)
        {
            var location = await Data.Locations
                .FindAsync(new object[] { id }, cancellationToken);

            if (location == null) 
                return Result.Failure(
                    Error.NotFound("Location.NotFound", 
                        "Location not found."));

            Data.Locations.Remove(location);
            await Data.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        public async Task<Result<IEnumerable<TOutputModel>>> 
            GetListings<TOutputModel>(
            Specification<Location> specification, 
            int skip = 0, 
            int take = int.MaxValue, 
            CancellationToken cancellationToken = default)
        {
            var listings = await mapper.ProjectTo<TOutputModel>(
                All()
                .Where(specification))
                .Skip(skip).Take(take)
                .ToListAsync(cancellationToken);

            return Result<IEnumerable<TOutputModel>>.Success(listings);
        }

        public async Task<Result<LocationDetailsOutputModel>> GetDetails(
            int id, 
            CancellationToken cancellationToken = default)
        {
            var details = await mapper.ProjectTo<LocationDetailsOutputModel>(
                All()
                .Where(l => l.Id == id))
                .FirstOrDefaultAsync(cancellationToken);

            return details is null ? 
                Result<LocationDetailsOutputModel>.Failure(
                    Error.NotFound("Location.NotFound", 
                        "Location details not found.")) : 
                        Result<LocationDetailsOutputModel>.Success(details);
        }

        public async Task<Result<int>> Total(
            Specification<Location> specification, 
            CancellationToken cancellationToken = default)
                => Result<int>.Success(
                    await All()
                    .Where(specification)
                    .CountAsync(cancellationToken));
    }
}