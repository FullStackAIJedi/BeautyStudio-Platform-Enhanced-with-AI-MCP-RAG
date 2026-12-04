namespace Salon.Application.Employees.Commands.DeleteCertifications
{
    using System.Collections.Generic;
    using MediatR;

    using SharedKernel.Results;

    public class DeleteEmployeeCertificationsCommand : IRequest<Result>
    {
        public int EmployeeId { get; set; }
        public List<int> CertificationIds { get; set; } = new();
    }
}
