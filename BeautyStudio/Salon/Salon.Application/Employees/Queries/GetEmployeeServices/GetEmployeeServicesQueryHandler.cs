namespace Salon.Application.Employees.Queries.GetEmployeeServices
{ 
    using MediatR;

    using Salon.Application.Services.Queries.Common;
    using SharedKernel.Results;

    public class GetEmployeeServicesQueryHandler : 
        IRequestHandler<GetEmployeeServicesQuery, Result<IEnumerable<ServiceOutputModel>>>
    {
        private readonly IEmployeeRepository employeeRepository;
        public GetEmployeeServicesQueryHandler(
            IEmployeeRepository employeeRepository) 
                => this.employeeRepository = employeeRepository;

        public async Task<Result<IEnumerable<ServiceOutputModel>>> Handle(
            GetEmployeeServicesQuery request, 
            CancellationToken cancellationToken)
                => await employeeRepository.GetEmployeeServices(
                    request.EmployeeId, cancellationToken);
    }
}
