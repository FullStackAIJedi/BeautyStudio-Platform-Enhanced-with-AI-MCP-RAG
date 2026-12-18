namespace Salon.Application.Employees.Commands.AssignEmployeesToService
{ 
    using Microsoft.Extensions.Logging;

    using MediatR;

    using Salon.Application.Services;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class AssignServiceEmployeesCommandHandler : 
        IRequestHandler<AssignServiceEmployeesCommand, Result>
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
            var validResult = await serviceRepository
                .GetValidEmployeeIdsForService(
                    request.ServiceId,
                    request.EmployeeIds,
                    cancellationToken);

            if (validResult.IsFailure)
                return Result.Failure(
                    Error.Failure(
                        "Employee.LocationMismatch",
                        "Employees do not belong to the service location."));

            var validEmployeeIds = validResult.Value;

            if (validEmployeeIds.Count == 0)
                return Result.Failure(Error.Validation(
                    "Employee.LocationMismatch",
                    "None of the employees belong to the service location."));
             
            var result = await serviceRepository
                .AssignEmployeesToService(
                    request.ServiceId,
                    validEmployeeIds,
                    cancellationToken);

            if (result.IsFailure)
                return result;

            logger.LogInformation(
                "Employees assigned to service. ActorUserId: {ActorUserId}, " +
                    "ServiceId: {ServiceId}, EmployeeCount: {EmployeeCount}",
                currentUser.UserId,
                request.ServiceId,
                validEmployeeIds.Count);

            return Result.Success();
            //var result = await serviceRepository
            //    .AssignEmployeesToService(
            //        request.ServiceId,
            //        request.EmployeeIds,
            //        cancellationToken);

            //if (result.IsFailure)
            //    return result;

            //logger.LogInformation(
            //    "Employees assigned to service. ActorUserId: {ActorUserId}, " +
            //        "ServiceId: {ServiceId}, EmployeeCount: {EmployeeCount}",
            //    currentUser.UserId,
            //    request.ServiceId,
            //    request.EmployeeIds.Count);

            //return Result.Success();
        }
    }
}
