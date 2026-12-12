namespace Salon.Application.Employees.Queries.EmployeeCertifications
{
    using MediatR; 
    using SharedKernel.Results;

    public class UpdateEmployeeCertificationCommand
        : IRequest<Result<CertificationOutputModel>>
    {
        public int EmployeeId { get; set; }
        public int CertificationId { get; set; }
        public CertificationInputModel Input { get; set; } = default!;
    }
}
