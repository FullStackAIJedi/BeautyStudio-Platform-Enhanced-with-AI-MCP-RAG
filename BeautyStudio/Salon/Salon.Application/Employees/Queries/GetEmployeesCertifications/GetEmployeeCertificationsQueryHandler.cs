namespace Salon.Application.Employees.Queries.GetEmployeesCertifications
{
    using System; 
    using System.Threading;
    using System.Threading.Tasks;

    using MediatR;

    using SharedKernel.Results;

    public class GetEmployeeCertificationsQueryHandler
        : IRequestHandler<
            GetEmployeeCertificationsQuery,
            Result<EmployeeCertificationsOutputModel>>
    {
        private const int PageSize = 10; 
        private readonly IEmployeeRepository employeeRepository;

        public GetEmployeeCertificationsQueryHandler(
            IEmployeeRepository employeeRepository) 
                => this.employeeRepository = employeeRepository;

        public async Task<Result<EmployeeCertificationsOutputModel>> Handle(
            GetEmployeeCertificationsQuery request,
            CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.Page);

            var output = await employeeRepository.GetEmployeeCertifications(
                page,
                PageSize,
                request.Search,
                cancellationToken);

            return Result<EmployeeCertificationsOutputModel>.Success(output);
        }
    }
}
