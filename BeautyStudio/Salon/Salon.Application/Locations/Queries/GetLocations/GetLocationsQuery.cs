namespace Salon.Application.Locations.Queries.GetLocations
{
    using MediatR;
    using SharedKernel.Results;

    public class GetLocationsQuery
        : IRequest<Result<LocationsOutputModel>>
    {
        public GetLocationsQuery(
            int page,
            string? search = null)
        {
            Page = page;
            Search = search;
        }

        public int Page { get; }
        public string? Search { get; }
    }
}
