namespace Salon.Application.Portfolio.Queries.Details
{ 
    using MediatR;
    using SharedKernel.Results;

    public class PortfolioDetailsQueryHandler : IRequestHandler<PortfolioDetailsQuery, Result<PortfolioDetailsOutputModel>>
    {
        private readonly IPortfolioRepository portfolioRepository;

        public PortfolioDetailsQueryHandler(IPortfolioRepository portfolioRepository) => this.portfolioRepository = portfolioRepository;

        public async Task<Result<PortfolioDetailsOutputModel>> Handle(PortfolioDetailsQuery request, CancellationToken cancellationToken)
            => await this.portfolioRepository.GetDetails(request.Id, cancellationToken);
    }
}
