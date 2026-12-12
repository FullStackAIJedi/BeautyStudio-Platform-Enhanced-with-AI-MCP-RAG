namespace Salon.Application.Employees.Queries.GetEmployeeCertificationsById
{
    using MediatR;

    using Salon.Application.Employees.Queries.GetEmployeesCertifications;
    using SharedKernel.Results;

    public class GetEmployeeCertificationsByIdQuery
            : IRequest<Result<EmployeeCertificationsOutputModel>>
    {
        public GetEmployeeCertificationsByIdQuery(
            int employeeId,
            int page = 1,
            string? search = null)
        {
            EmployeeId = employeeId;
            Page = page;
            Search = search;
        }

        public int EmployeeId { get; }
        public int Page { get; }
        public string? Search { get; }
    }
}
