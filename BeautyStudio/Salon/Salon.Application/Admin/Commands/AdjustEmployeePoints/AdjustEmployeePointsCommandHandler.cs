namespace Salon.Application.Admin.Commands.AdjustEmployeePoints
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Application.Employees;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class AdjustEmployeePointsCommandHandler : IRequestHandler<AdjustEmployeePointsCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<AdjustEmployeePointsCommandHandler> logger;

        public AdjustEmployeePointsCommandHandler(
            IEmployeeRepository employeeRepository,
            ICurrentUser currentUser,
            ILogger<AdjustEmployeePointsCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            AdjustEmployeePointsCommand request,
            CancellationToken cancellationToken)
        {
            var findResult = await this.employeeRepository.Find(
                request.EmployeeId,
                cancellationToken);

            if (findResult.IsFailure)
                return findResult;

            var employee = findResult.Value;

            if (employee.UserId == this.currentUser.UserId &&
                request.PointsDelta < 0)
            {
                this.logger.LogWarning(
                    "Self-penalty attempt. ActorUserId: {ActorUserId}, EmployeeId: {EmployeeId}, PointsDelta: {PointsDelta}",
                    this.currentUser.UserId,
                    request.EmployeeId,
                    request.PointsDelta);

                return Result.Failure(
                    Error.Forbidden(
                        "Employee.SelfPenalty",
                        "You cannot penalize yourself."));
            }

            employee.AdjustPoints(
                request.PointsDelta,
                request.Reason,
                request.Description,
                this.currentUser.UserId);

            await this.employeeRepository.Save(
                employee,
                cancellationToken);

            this.logger.LogInformation(
                "Employee points adjusted. ActorUserId: {ActorUserId}, EmployeeId: {EmployeeId}, PointsDelta: {PointsDelta}",
                this.currentUser.UserId,
                employee.Id,
                request.PointsDelta);

            return Result.Success();
        }
    }
}
