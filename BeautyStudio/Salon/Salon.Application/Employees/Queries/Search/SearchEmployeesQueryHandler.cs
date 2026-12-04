namespace Salon.Application.Employees.Queries.Search
{ 
    using Microsoft.Extensions.Logging;

    using MediatR;

    using Salon.Application.Employees.Queries.Common;
    using Salon.Domain.Specifications.Employees;
    using SharedKernel.Results;

    public class SearchEmployeesQueryHandler : 
        IRequestHandler<SearchEmployeesQuery, Result<SearchEmployeesOutputModel>>
    {
        private const int EmployeesPerPage = 10;
        private readonly IEmployeeRepository employeeRepository;
        private readonly ILogger<SearchEmployeesQueryHandler> _logger;

        public SearchEmployeesQueryHandler(
            IEmployeeRepository employeeRepository, 
            ILogger<SearchEmployeesQueryHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this._logger = logger;
        }

        public async Task<Result<SearchEmployeesOutputModel>> Handle(
            SearchEmployeesQuery request, 
            CancellationToken cancellationToken)
        {
            var spec = new EmployeeByRoleSpecification(request.RoleId)
                .And(new EmployeeByNameSpecification(request.Search));

            var skip = (request.Page - 1) * EmployeesPerPage;

            var listingsResult = await employeeRepository
                .GetListings<EmployeeOutputModel>(
                    spec, skip, EmployeesPerPage, cancellationToken);
            
            var totalResult = await employeeRepository.Total(spec, cancellationToken);

            if (listingsResult.IsFailure) 
                return Result<SearchEmployeesOutputModel>
                    .Failure(listingsResult.Errors.ToArray());

            if (totalResult.IsFailure) 
                return Result<SearchEmployeesOutputModel>
                    .Failure(totalResult.Errors.ToArray());

            var totalPages = (int)Math.Ceiling((double)totalResult.Value / EmployeesPerPage);

            return Result<SearchEmployeesOutputModel>
                .Success(new SearchEmployeesOutputModel(
                    listingsResult.Value, request.Page, totalPages));
        }
    }
}
