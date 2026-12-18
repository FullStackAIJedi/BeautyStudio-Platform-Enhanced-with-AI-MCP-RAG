namespace Salon.Application.Employees.Queries.GetEmployeesCertifications
{
    using MediatR;
    using SharedKernel.Results;

    public class GetEmployeeCertificationsQuery
        : IRequest<Result<EmployeeCertificationsOutputModel>>
    {
        public GetEmployeeCertificationsQuery(
            int page, 
            string? search = null)
        {
            Page = page;
            Search = search;
        }

        public int Page { get; }
        public string? Search { get; }
    }
}
