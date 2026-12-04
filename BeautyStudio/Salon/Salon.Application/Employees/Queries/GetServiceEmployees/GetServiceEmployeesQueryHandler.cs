namespace Salon.Application.Employees.Queries.GetServiceEmployees
{
    using MediatR;

    using Salon.Application.Employees.Queries.Common;
    using SharedKernel.Results;

    internal class GetServiceEmployeesQueryHandler
        : IRequestHandler<GetServiceEmployeesQuery, Result<IEnumerable<EmployeeOutputModel>>>
    {
        private readonly IEmployeeRepository repository; 
        public GetServiceEmployeesQueryHandler(IEmployeeRepository repository)
            => this.repository = repository;

        public async Task<Result<IEnumerable<EmployeeOutputModel>>> Handle(
            GetServiceEmployeesQuery request,
            CancellationToken cancellationToken)
            => await this.repository.GetServiceEmployees(
                request.ServiceId,
                cancellationToken);
    }
}
