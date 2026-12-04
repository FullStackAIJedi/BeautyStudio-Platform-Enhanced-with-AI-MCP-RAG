namespace Salon.Application.Clients.Queries.Search
{ 
    using MediatR;
    using SharedKernel.Results;

    public class SearchClientsQuery : IRequest<Result<SearchClientsOutputModel>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
    }
}
