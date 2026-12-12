namespace Salon.Application.Employees.Queries.GetEmployeeCertificationsById
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    using MediatR;

    using Salon.Application.Employees.Queries.GetEmployeesCertifications;
    using SharedKernel.Results;

    public class GetEmployeeCertificationsByIdQueryHandler
        : IRequestHandler<
            GetEmployeeCertificationsByIdQuery,
            Result<EmployeeCertificationsOutputModel>>
    {
        private const int PageSize = 10;
        private readonly IEmployeeRepository employeeRepository; 
        public GetEmployeeCertificationsByIdQueryHandler(
            IEmployeeRepository employeeRepository)
                => this.employeeRepository = employeeRepository;

        public async Task<Result<EmployeeCertificationsOutputModel>> Handle(
            GetEmployeeCertificationsByIdQuery request,
            CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.Page);

            var output = await this.employeeRepository.GetEmployeeCertificationsById(
                request.EmployeeId,
                page,
                PageSize,
                request.Search,
                cancellationToken);

            return Result<EmployeeCertificationsOutputModel>.Success(output);
        }
    }
}
