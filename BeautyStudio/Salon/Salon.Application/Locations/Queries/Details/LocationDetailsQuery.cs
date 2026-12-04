namespace Salon.Application.Locations.Queries.Details
{ 
    using MediatR;
    using SharedKernel.Results;

    public class LocationDetailsQuery : IRequest<Result<LocationDetailsOutputModel>>
    {
        public int Id { get; set; }
    }
}
