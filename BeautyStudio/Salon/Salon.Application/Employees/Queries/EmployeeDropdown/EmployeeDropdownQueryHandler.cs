namespace Salon.Application.Employees.Queries.EmployeeDropdown
{  
    using MediatR;
    using SharedKernel.Results;

    public class EmployeeDropdownQueryHandler
        : IRequestHandler<EmployeeDropdownQuery, Result<PagedResult<EmployeeDropdownModel>>>
    {
        private readonly IEmployeeRepository employeeRepository; 
        public EmployeeDropdownQueryHandler(
            IEmployeeRepository employeeRepository)
                => this.employeeRepository = employeeRepository;

        public async Task<Result<PagedResult<EmployeeDropdownModel>>> Handle(
            EmployeeDropdownQuery request,
            CancellationToken cancellationToken)
        {
            var employeesResult =
                await employeeRepository.GetDropdownListings(
                    request.FirstName,
                    request.LastName,
                    skip: (request.Page - 1) * request.PageSize,
                    take: request.PageSize + 1,
                    cancellationToken: cancellationToken);

            if (employeesResult.IsFailure)
            {
                return Result<PagedResult<EmployeeDropdownModel>>.Failure(
                    employeesResult.Errors.ToArray());
            }

            var employees = employeesResult.Value.ToList();

            var hasNextPage = employees.Count > request.PageSize;

            if (hasNextPage)
            {
                employees.RemoveAt(employees.Count - 1);
            }

            var result = PagedResult<EmployeeDropdownModel>.Create(
                employees,
                request.Page,
                request.PageSize,
                hasNextPage);

            return Result<PagedResult<EmployeeDropdownModel>>.Success(result);
        }
    } 
}
