namespace Salon.Application.Employees.Queries.GetEmployeePortfolio
{
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using MediatR;
     
    using SharedKernel.Results;

    public class GetEmployeePortfolioQueryHandler
        : IRequestHandler<
            GetEmployeePortfolioQuery,
            Result<PagedResult<PortfolioItemOutputModel>>>
    {
        private readonly IEmployeeRepository portfolioRepository; 
        public GetEmployeePortfolioQueryHandler(
            IEmployeeRepository portfolioRepository)
                => this.portfolioRepository = portfolioRepository;

        public async Task<Result<PagedResult<PortfolioItemOutputModel>>> Handle(
            GetEmployeePortfolioQuery request,
            CancellationToken cancellationToken)
        {
            var portfolioResult =
                await portfolioRepository.GetByEmployeeIdAsync(
                    request.EmployeeId,
                    request.Search,
                    skip: (request.Page - 1) * request.PageSize,
                    take: request.PageSize + 1,
                    cancellationToken: cancellationToken);

            if (portfolioResult.IsFailure)
            {
                return Result<PagedResult<PortfolioItemOutputModel>>.Failure(
                    portfolioResult.Errors.ToArray());
            }

            var items = portfolioResult.Value.ToList();
            var hasNextPage = items.Count > request.PageSize;

            if (hasNextPage)
                items.RemoveAt(items.Count - 1);

            var data = items.Select(item => new PortfolioItemOutputModel
            {
                Id = item.Id,
                EmployeeId = item.EmployeeId,
                ServiceId = item.ServiceId,
                Title = item.Title,
                Description = item.Description,
                LocationId = item.LocationId,
                ImageUrl1 = item.ImageUrl1,
                ImageUrl2 = item.ImageUrl2,
                ImageUrl3 = item.ImageUrl3,
                ImageUrl4 = item.ImageUrl4,
                ImageUrl5 = item.ImageUrl5,
                ImageUrl6 = item.ImageUrl6,
                ServiceDate = item.ServiceDate,
                IsPublished = item.IsPublished,
                IsFeatured = item.IsFeatured,
                PositiveVotes = item.PositiveVotes,
                NegativeVotes = item.NegativeVotes,
                TagIds = item.TagIds
            }).ToList();

            var result = PagedResult<PortfolioItemOutputModel>.Create(
                data,
                request.Page,
                request.PageSize,
                hasNextPage);

            return Result<PagedResult<PortfolioItemOutputModel>>.Success(result);
        }
    }
}