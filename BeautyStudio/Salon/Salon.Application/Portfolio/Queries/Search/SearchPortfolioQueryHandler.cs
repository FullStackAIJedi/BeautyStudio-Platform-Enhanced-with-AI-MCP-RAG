namespace Salon.Application.Portfolio.Queries.Search
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Application.Portfolio.Queries.Common;
    using Salon.Domain.Specifications.Portfolio;
    using SharedKernel.Results;

    public class SearchPortfolioQueryHandler : IRequestHandler<SearchPortfolioQuery, Result<SearchPortfolioOutputModel>>
    {
        private const int PortfolioPerPage = 12;
        private readonly IPortfolioRepository portfolioRepository;
        private readonly ILogger<SearchPortfolioQueryHandler> _logger;

        public SearchPortfolioQueryHandler(IPortfolioRepository portfolioRepository, ILogger<SearchPortfolioQueryHandler> logger)
        {
            this.portfolioRepository = portfolioRepository;
            _logger = logger;
        }

        public async Task<Result<SearchPortfolioOutputModel>> Handle(SearchPortfolioQuery request, CancellationToken cancellationToken)
        {
            var spec = new PortfolioByEmployeeSpecification(request.EmployeeId)
                .And(new PortfolioByServiceSpecification(request.ServiceId))
                .And(new PortfolioByTitleSpecification(request.Search));

            var skip = (request.Page - 1) * PortfolioPerPage;

            var listingsResult = await this.portfolioRepository.GetListings<PortfolioItemOutputModel>(spec, skip, PortfolioPerPage, cancellationToken);
            var totalResult = await this.portfolioRepository.Total(spec, cancellationToken);

            if (listingsResult.IsFailure) return Result<SearchPortfolioOutputModel>.Failure(listingsResult.Errors.ToArray());
            if (totalResult.IsFailure) return Result<SearchPortfolioOutputModel>.Failure(totalResult.Errors.ToArray());

            var totalPages = (int)Math.Ceiling((double)totalResult.Value / PortfolioPerPage);

            return Result<SearchPortfolioOutputModel>.Success(new SearchPortfolioOutputModel(listingsResult.Value, request.Page, totalPages));
        }
    }
}
