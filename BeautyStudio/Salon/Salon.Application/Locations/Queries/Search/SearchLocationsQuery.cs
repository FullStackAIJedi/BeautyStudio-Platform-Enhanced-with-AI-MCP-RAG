namespace Salon.Application.Locations.Queries.Search
{ 
    using MediatR;
    using SharedKernel.Results;

    public class SearchLocationsQuery : IRequest<Result<SearchLocationsOutputModel>>
    {
        public string? City { get; set; }
        public string? Country { get; set; }
        public bool? IsAvailable { get; set; }
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
    }
}
