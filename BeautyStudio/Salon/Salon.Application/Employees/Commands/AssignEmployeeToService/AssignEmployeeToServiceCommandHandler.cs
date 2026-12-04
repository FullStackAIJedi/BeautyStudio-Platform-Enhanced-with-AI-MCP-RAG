namespace Salon.Application.Employees.Commands.AssignEmployeeToService
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class AssignEmployeeToServiceCommandHandler : IRequestHandler<AssignEmployeeToServiceCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<AssignEmployeeToServiceCommandHandler> logger;

        public AssignEmployeeToServiceCommandHandler(
            IEmployeeRepository employeeRepository,
            ICurrentUser currentUser,
            ILogger<AssignEmployeeToServiceCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            AssignEmployeeToServiceCommand request,
            CancellationToken cancellationToken)
        {
            var result = await this.employeeRepository.AssignEmployeeToService(
                request.EmployeeId,
                request.ServiceId,
                cancellationToken);

            if (result.IsFailure)
                return result;

            this.logger.LogInformation(
                "Employee assigned to service. ActorUserId: {ActorUserId}, EmployeeId: {EmployeeId}, ServiceId: {ServiceId}",
                this.currentUser.UserId,
                request.EmployeeId,
                request.ServiceId);

            return Result.Success();
        }
    }
}
