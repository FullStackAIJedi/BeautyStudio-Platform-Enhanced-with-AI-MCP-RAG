namespace Salon.Application.Clients.Queries.Search
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Application.Clients.Queries.Common;
    using Salon.Domain.Specifications.Clients;
    using SharedKernel.Results;

    public class SearchClientsQueryHandler : IRequestHandler<SearchClientsQuery, Result<SearchClientsOutputModel>>
    {
        private const int ClientsPerPage = 20;
        private readonly IClientRepository clientRepository;
        private readonly ILogger<SearchClientsQueryHandler> _logger;

        public SearchClientsQueryHandler(IClientRepository clientRepository, ILogger<SearchClientsQueryHandler> logger)
        {
            this.clientRepository = clientRepository;
            _logger = logger;
        }

        public async Task<Result<SearchClientsOutputModel>> Handle(SearchClientsQuery request, CancellationToken cancellationToken)
        {
            var spec = new ClientByNameSpecification(request.Search);
            var skip = (request.Page - 1) * ClientsPerPage;

            var listingsResult = await this.clientRepository.GetListings<ClientOutputModel>(spec, skip, ClientsPerPage, cancellationToken);
            var totalResult = await this.clientRepository.Total(spec, cancellationToken);

            if (listingsResult.IsFailure) return Result<SearchClientsOutputModel>.Failure(listingsResult.Errors.ToArray());
            if (totalResult.IsFailure) return Result<SearchClientsOutputModel>.Failure(totalResult.Errors.ToArray());

            var totalPages = (int)Math.Ceiling((double)totalResult.Value / ClientsPerPage);

            return Result<SearchClientsOutputModel>.Success(new SearchClientsOutputModel(listingsResult.Value, request.Page, totalPages));
        }
    }
}
