namespace Salon.Application.Employees.Commands.AssignEmployeesToService
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Application.Services;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class AssignServiceEmployeesCommandHandler : IRequestHandler<AssignServiceEmployeesCommand, Result>
    {
        private readonly IServiceRepository serviceRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<AssignServiceEmployeesCommandHandler> logger;

        public AssignServiceEmployeesCommandHandler(
            IServiceRepository serviceRepository,
            ICurrentUser currentUser,
            ILogger<AssignServiceEmployeesCommandHandler> logger)
        {
            this.serviceRepository = serviceRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            AssignServiceEmployeesCommand request,
            CancellationToken cancellationToken)
        {
            var result = await this.serviceRepository.AssignEmployeesToService(
                request.ServiceId,
                request.EmployeeIds,
                cancellationToken);

            if (result.IsFailure)
                return result;

            this.logger.LogInformation(
                "Employees assigned to service. ActorUserId: {ActorUserId}, ServiceId: {ServiceId}, EmployeeCount: {EmployeeCount}",
                this.currentUser.UserId,
                request.ServiceId,
                request.EmployeeIds.Count);

            return Result.Success();
        }
    }
}
