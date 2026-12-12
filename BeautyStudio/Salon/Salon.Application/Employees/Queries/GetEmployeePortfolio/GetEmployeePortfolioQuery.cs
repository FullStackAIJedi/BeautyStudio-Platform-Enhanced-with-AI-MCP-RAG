namespace Salon.Application.Employees.Queries.GetEmployeePortfolio
{
    using MediatR;
    using SharedKernel.Results;

    public class GetEmployeePortfolioQuery
        : IRequest<Result<PagedResult<PortfolioItemOutputModel>>>
    {
        public GetEmployeePortfolioQuery(
            int employeeId,
            int page = 1,
            int pageSize = 10,
            string? search = null)
        {
            EmployeeId = employeeId;
            Page = page;
            PageSize = pageSize;
            Search = search;
        }

        public int EmployeeId { get; }
        public int Page { get; }
        public int PageSize { get; }
        public string? Search { get; }
    }
}