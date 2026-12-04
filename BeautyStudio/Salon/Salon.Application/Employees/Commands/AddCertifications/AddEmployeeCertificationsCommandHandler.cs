namespace Salon.Application.Employees.Commands.AddCertifications
{
    using Microsoft.Extensions.Logging;
    using MediatR;

    using SharedKernel.Results;
    using SharedKernel.Security;

    public class AddEmployeeCertificationsCommandHandler : IRequestHandler<AddEmployeeCertificationsCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<AddEmployeeCertificationsCommandHandler> logger;

        public AddEmployeeCertificationsCommandHandler(
                    IEmployeeRepository employeeRepository,
                    ICurrentUser currentUser,
                    ILogger<AddEmployeeCertificationsCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }
        public async Task<Result> Handle(
            AddEmployeeCertificationsCommand request, 
            CancellationToken cancellationToken)
        {
            await this.employeeRepository.AddCertifications(
                request.EmployeeId, 
                request.Certifications, 
                cancellationToken);

            this.logger.LogInformation(
                "Certifications added to employee. ActorUserId: {ActorUserId}, EmployeeId: {EmployeeId}, CertificationCount: {CertificationCount}",
                this.currentUser.UserId,
                request.EmployeeId,
                request.Certifications.Count());

            return Result.Success();
        }
    }
}
