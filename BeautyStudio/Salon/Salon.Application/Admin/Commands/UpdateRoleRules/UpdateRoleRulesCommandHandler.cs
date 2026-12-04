namespace Salon.Application.Admin.Commands.UpdateRoleRules
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Application.Admin;
    using Salon.Domain.Specifications.Roles;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class UpdateRoleRulesCommandHandler : IRequestHandler<UpdateRoleRulesCommand, Result>
    {
        private readonly IRoleRulesRepository roleRulesRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<UpdateRoleRulesCommandHandler> logger;

        public UpdateRoleRulesCommandHandler(
            IRoleRulesRepository roleRulesRepository,
            ICurrentUser currentUser,
            ILogger<UpdateRoleRulesCommandHandler> logger)
        {
            this.roleRulesRepository = roleRulesRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            UpdateRoleRulesCommand request,
            CancellationToken cancellationToken)
        {
            if (!RoleManagementScope.CanManage(
                this.currentUser.RoleLevel,
                request.RoleId))
            {
                this.logger.LogWarning(
                    "Unauthorized role rules update attempt. ActorUserId: {ActorUserId}, ActorRoleLevel: {ActorRoleLevel}, TargetRoleId: {TargetRoleId}",
                    this.currentUser.UserId,
                    this.currentUser.RoleLevel,
                    request.RoleId);

                return Result.Failure(
                    Error.Forbidden(
                        "RoleRules.Forbidden",
                        "You don't have permission to manage rules for this role."));
            }

            await this.roleRulesRepository.ReplaceRules(
                request.RoleId,
                request.PermissionCodes,
                request.ResponsibilityCodes,
                cancellationToken);

            this.logger.LogInformation(
                "Role rules updated. ActorUserId: {ActorUserId}, TargetRoleId: {TargetRoleId}, PermissionCount: {PermissionCount}, ResponsibilityCount: {ResponsibilityCount}",
                this.currentUser.UserId,
                request.RoleId,
                request.PermissionCodes.Count,
                request.ResponsibilityCodes.Count);

            return Result.Success();
        }
    }
}
