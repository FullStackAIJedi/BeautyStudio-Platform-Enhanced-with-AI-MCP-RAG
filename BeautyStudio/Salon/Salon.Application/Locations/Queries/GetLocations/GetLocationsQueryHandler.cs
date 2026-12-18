namespace Salon.Application.Locations.Queries.GetLocations
{
    using MediatR; 
    using SharedKernel.Results;

    public class GetLocationsQueryHandler 
        : IRequestHandler<GetLocationsQuery, Result<LocationsOutputModel>>
    {
        private const int PageSize = 10;
        private readonly ILocationRepository locationRepository;

        public GetLocationsQueryHandler(
            ILocationRepository locationRepository)
                => this.locationRepository = locationRepository;

        public async Task<Result<LocationsOutputModel>> Handle(
            GetLocationsQuery request,
            CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.Page);

            var output = await locationRepository.GetLocations(
                page,
                PageSize,
                request.Search,
                cancellationToken);

            return Result<LocationsOutputModel>.Success(output);
        }
    }
}
