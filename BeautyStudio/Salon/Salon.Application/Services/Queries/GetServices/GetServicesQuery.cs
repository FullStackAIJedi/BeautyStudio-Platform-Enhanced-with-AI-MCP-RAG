namespace Salon.Application.Services.Queries.GetServices
{
    using MediatR; 
    using SharedKernel.Results;

    public class GetServicesQuery
        : IRequest<Result<ServicesOutputModel>>
    {
        public GetServicesQuery(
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
