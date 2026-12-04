namespace Salon.Application.Locations.Queries.Search
{ 
    using MediatR;
    using Microsoft.Extensions.Logging; 

    using Salon.Domain.Specifications.Locations;
    using SharedKernel.Results;

    public class SearchLocationsQueryHandler : IRequestHandler<SearchLocationsQuery, Result<SearchLocationsOutputModel>>
    {
        private const int LocationsPerPage = 20;
        private readonly ILocationRepository locationRepository;
        private readonly ILogger<SearchLocationsQueryHandler> _logger;

        public SearchLocationsQueryHandler(ILocationRepository locationRepository, ILogger<SearchLocationsQueryHandler> logger)
        {
            this.locationRepository = locationRepository;
            _logger = logger;
        }

        public async Task<Result<SearchLocationsOutputModel>> Handle(SearchLocationsQuery request, CancellationToken cancellationToken)
        {
            var spec = new LocationByCitySpecification(request.City)
                .And(new LocationByCountrySpecification(request.Country))
                .And(new LocationByAvailabilitySpecification(request.IsAvailable))
                .And(new LocationByNameSpecification(request.Search));

            var skip = (request.Page - 1) * LocationsPerPage;

            var listingsResult = await this.locationRepository.GetListings<LocationOutputModel>(spec, skip, LocationsPerPage, cancellationToken);
            var totalResult = await this.locationRepository.Total(spec, cancellationToken);

            if (listingsResult.IsFailure) return Result<SearchLocationsOutputModel>.Failure(listingsResult.Errors.ToArray());
            if (totalResult.IsFailure) return Result<SearchLocationsOutputModel>.Failure(totalResult.Errors.ToArray());

            var totalPages = (int)Math.Ceiling((double)totalResult.Value / LocationsPerPage);

            return Result<SearchLocationsOutputModel>.Success(new SearchLocationsOutputModel(listingsResult.Value, request.Page, totalPages));
        }
    }
}
