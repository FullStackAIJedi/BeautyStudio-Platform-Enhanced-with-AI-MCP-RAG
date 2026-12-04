namespace Salon.Application.Portfolio.Queries.Details
{ 
    using MediatR;
    using SharedKernel.Results;

    public class PortfolioDetailsQuery : IRequest<Result<PortfolioDetailsOutputModel>>
    {
        public int Id { get; set; }
    }
}
