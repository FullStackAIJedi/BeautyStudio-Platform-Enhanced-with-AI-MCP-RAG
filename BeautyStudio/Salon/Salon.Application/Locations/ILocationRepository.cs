namespace Salon.Application.Locations
{
    using Salon.Application.Locations.Queries.Details;
    using Salon.Application.Locations.Queries.GetLocations;
    using Salon.Domain.Models.Locations;

    using SharedKernel.Models;
    using SharedKernel.Results;

    public interface ILocationRepository
    {
        Task<LocationsOutputModel> GetLocations(
            int page,
            int pageSize,
            string? search,
            CancellationToken cancellationToken);

        Task<Result<Location>> Find(
            int id, 
            CancellationToken cancellationToken = default);

        Task Save(
            Location location, 
            CancellationToken cancellationToken = default);

        Task<Result> Delete(
            int id, 
            CancellationToken cancellationToken = default);

        Task<Result<IEnumerable<TOutputModel>>> 
            GetListings<TOutputModel>(
            Specification<Location> specification, 
            int skip = 0, 
            int take = int.MaxValue, 
            CancellationToken cancellationToken = default);

        Task<Result<LocationDetailsOutputModel>> GetDetails(
            int id, 
            CancellationToken cancellationToken = default);

        Task<Result<int>> Total(
            Specification<Location> specification, 
            CancellationToken cancellationToken = default);
    }
}
