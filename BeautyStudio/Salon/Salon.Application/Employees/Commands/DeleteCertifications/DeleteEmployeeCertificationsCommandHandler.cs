namespace Salon.Application.Employees.Commands.DeleteCertifications
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class DeleteEmployeeCertificationsCommandHandler : IRequestHandler<DeleteEmployeeCertificationsCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<DeleteEmployeeCertificationsCommandHandler> logger;

        public DeleteEmployeeCertificationsCommandHandler(
            IEmployeeRepository employeeRepository,
            ICurrentUser currentUser,
            ILogger<DeleteEmployeeCertificationsCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
             DeleteEmployeeCertificationsCommand request,
             CancellationToken cancellationToken)
        {
            var result = await this.employeeRepository.DeleteCertifications(
                request.EmployeeId,
                request.CertificationIds,
                cancellationToken);

            if (result.IsFailure)
                return result;

            this.logger.LogInformation(
                "Employee certifications deleted. ActorUserId: {ActorUserId}, EmployeeId: {EmployeeId}, CertificationCount: {CertificationCount}",
                this.currentUser.UserId,
                request.EmployeeId,
                request.CertificationIds.Count);

            return Result.Success();
        }
    }
}
