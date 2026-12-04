namespace Salon.Application.Locations.Queries.Details
{ 
    using MediatR;
    using SharedKernel.Results;

    public class LocationDetailsQueryHandler : IRequestHandler<LocationDetailsQuery, Result<LocationDetailsOutputModel>>
    {
        private readonly ILocationRepository locationRepository;

        public LocationDetailsQueryHandler(ILocationRepository locationRepository) => this.locationRepository = locationRepository;

        public async Task<Result<LocationDetailsOutputModel>> Handle(LocationDetailsQuery request, CancellationToken cancellationToken)
            => await this.locationRepository.GetDetails(request.Id, cancellationToken);
    }
}
