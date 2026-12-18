namespace Salon.Application.Employees.Commands.UpdateCertifications
{
    using MediatR;
    using SharedKernel.Results;

    public class UpdateEmployeeCertificationCommand
        : IRequest<Result<UpdateCertificationOutputModel>>
    {
        public int EmployeeId { get; set; }
        public int CertificationId { get; set; }
        public UpdateCertificationInputModel Input { get; set; } = default!;
    }
}
