namespace Salon.Application.Employees.Queries.Search
{ 
    using MediatR;
    using SharedKernel.Results;

    public class SearchEmployeesQuery : IRequest<Result<SearchEmployeesOutputModel>>
    {
        public string? Search { get; set; }
        public int? RoleId { get; set; }
        public int Page { get; set; } = 1;
    }
}
