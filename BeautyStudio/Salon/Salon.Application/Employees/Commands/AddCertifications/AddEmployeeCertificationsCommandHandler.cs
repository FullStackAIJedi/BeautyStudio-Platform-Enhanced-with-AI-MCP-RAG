namespace Salon.Application.Employees.Commands.AddCertifications
{
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.Extensions.Logging;

    using MediatR;

    using Salon.Application.Employees.Services;
    using SharedKernel.Security;
    using SharedKernel.Results;
 
    public class AddEmployeeCertificationsCommandHandler
        : IRequestHandler<AddEmployeeCertificationsCommand, Result>
    {
        private readonly IEmployeeService employeeService;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<AddEmployeeCertificationsCommandHandler> logger;

        public AddEmployeeCertificationsCommandHandler(
            IEmployeeService employeeService,
            ICurrentUser currentUser,
            ILogger<AddEmployeeCertificationsCommandHandler> logger)
        {
            this.employeeService = employeeService;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            AddEmployeeCertificationsCommand request,
            CancellationToken cancellationToken)
        {
            var certification = new AddEmployeeCertificationInputModel
            {
                EmployeeId = request.EmployeeId,
                Title = request.Title,
                Issuer = request.Issuer,
                CertificateNumber = request.CertificateNumber,
                IssuedAt = request.IssuedAt,
                ExpiresAt = request.ExpiresAt,
                DocumentUrl = request.DocumentUrl
            };

            var result = await employeeService
                .AddCertification(
                    certification,
                    cancellationToken);

            if (result.IsFailure)
                return result;

            logger.LogInformation(
                "Certification added to employee. ActorUserId: " +
                    "{ActorUserId}, EmployeeId: {EmployeeId}",
                currentUser.UserId,
                request.EmployeeId);

            return Result.Success();
        }
    }
}