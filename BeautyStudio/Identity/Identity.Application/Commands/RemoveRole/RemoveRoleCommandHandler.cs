namespace Identity.Application.Commands.RemoveRole
{
    using Microsoft.Extensions.Logging;
    using MediatR;

    using Identity.Application.Common;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class RemoveRoleCommandHandler 
        : IRequestHandler<RemoveRoleCommand, Result>
    {
        private readonly IIdentity identity;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<RemoveRoleCommandHandler> logger;

        public RemoveRoleCommandHandler(
            IIdentity identity,
            ICurrentUser currentUser,
            ILogger<RemoveRoleCommandHandler> logger
            )
        {
            this.identity = identity;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            RemoveRoleCommand request, 
            CancellationToken cancellationToken)
        {
            var result = await identity
                .RemoveRole(request.UserId, request.RoleId);
            
            if (result.IsSuccess)
            {
                this.logger.LogInformation(
                    "Role removed from user. ActorUserId: " +
                    "{ActorUserId}, TargetUserId: {TargetUserId}, RoleId: {RoleId}",
                    currentUser.UserId,
                    request.UserId,
                    request.RoleId);
            }

            return result; 
        }
          
    }
}
