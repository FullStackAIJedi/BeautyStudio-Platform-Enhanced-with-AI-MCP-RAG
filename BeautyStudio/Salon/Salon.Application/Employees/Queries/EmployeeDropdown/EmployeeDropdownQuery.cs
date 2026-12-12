namespace Salon.Application.Employees.Queries.EmployeeDropdown
{
    using MediatR;
    using SharedKernel.Results;

    public class EmployeeDropdownQuery
        : IRequest<Result<PagedResult<EmployeeDropdownModel>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
