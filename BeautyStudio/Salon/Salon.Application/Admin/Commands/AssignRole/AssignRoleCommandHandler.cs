namespace Salon.Application.Admin.Commands.AssignRole
{
    
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Application.Employees;
    using Salon.Domain.Specifications.Roles;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class AssignRoleCommandHandler : IRequestHandler<AssignRoleCommand, Result>
    {
        private readonly IEmployeeRepository employeeRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<AssignRoleCommandHandler> _logger;

        public AssignRoleCommandHandler(
            IEmployeeRepository employeeRepository,
            ICurrentUser currentUser,
            ILogger<AssignRoleCommandHandler> logger)
        {
            this.employeeRepository = employeeRepository;
            this.currentUser = currentUser;
            _logger = logger;
        }

        public async Task<Result> Handle(AssignRoleCommand request, CancellationToken cancellationToken)
        {
            if (!RoleManagementScope.CanManage(
                            this.currentUser.RoleLevel,
                            request.RoleId))
            {
                this._logger.LogWarning(
                    "Unauthorized role assignment attempt. ActorUserId: {ActorUserId}, " +
                    "ActorRoleLevel: {ActorRoleLevel}, TargetEmployeeId: {TargetEmployeeId}, TargetRoleId: {TargetRoleId}",
                    this.currentUser.UserId,
                    this.currentUser.RoleLevel,
                    request.EmployeeId,
                    request.RoleId);

                return Result.Failure(
                    Error.Forbidden(
                        "Employee.AssignRoleForbidden",
                        "You don't have permission to assign this role."));
            }

            var findResult = await this.employeeRepository.Find(request.EmployeeId, cancellationToken);
            if (findResult.IsFailure) return findResult;

            var employee = findResult.Value;
            employee.ChangeRole(request.RoleId);

            await this.employeeRepository.Save(employee, cancellationToken);
            this._logger.LogInformation(
                "Role assigned to employee. ActorUserId: " +
                "{ActorUserId}, EmployeeId: {EmployeeId}, RoleId: {RoleId}",
                this.currentUser.UserId,
                request.EmployeeId,
                request.RoleId);

            return Result.Success();
        }
    }
}
