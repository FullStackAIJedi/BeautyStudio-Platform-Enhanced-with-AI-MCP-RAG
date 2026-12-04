namespace Salon.Application.Employees.Commands.RemoveEmployeeFromService
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class RemoveEmployeeFromServiceCommandHandler : IRequestHandler<RemoveEmployeeFromServiceCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<RemoveEmployeeFromServiceCommandHandler> logger;
        public RemoveEmployeeFromServiceCommandHandler(
            IEmployeeRepository employeeRepository,
            ICurrentUser currentUser,
            ILogger<RemoveEmployeeFromServiceCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(RemoveEmployeeFromServiceCommand request, CancellationToken cancellationToken)
        {
            var result = await this.employeeRepository.RemoveEmployeeFromService(
                            request.EmployeeId,
                            request.ServiceId,
                            cancellationToken);

            if (result.IsFailure)
                return result;

            this.logger.LogInformation(
                "Employee removed from service. ActorUserId: {ActorUserId}, EmployeeId: {EmployeeId}, ServiceId: {ServiceId}",
                this.currentUser.UserId,
                request.EmployeeId,
                request.ServiceId);

            return Result.Success();
        }
    }
}
