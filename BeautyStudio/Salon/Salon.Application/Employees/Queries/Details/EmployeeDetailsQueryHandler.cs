namespace Salon.Application.Employees.Queries.Details
{ 
    using MediatR;
    using SharedKernel.Results;

    public class EmployeeDetailsQueryHandler : 
        IRequestHandler<EmployeeDetailsQuery, Result<EmployeeDetailsOutputModel>>
    {
        private readonly IEmployeeRepository employeeRepository;

        public EmployeeDetailsQueryHandler(IEmployeeRepository employeeRepository) 
            => this.employeeRepository = employeeRepository;

        public async Task<Result<EmployeeDetailsOutputModel>> Handle(
            EmployeeDetailsQuery request, 
            CancellationToken cancellationToken)
                => await this.employeeRepository.GetDetails(
                    request.Id, 
                    cancellationToken);
    }
}
