namespace Salon.Application.Services.Queries.Search
{ 
    using MediatR;
    using SharedKernel.Results;

    public class SearchServicesQuery : IRequest<Result<SearchServicesOutputModel>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
    }
}
