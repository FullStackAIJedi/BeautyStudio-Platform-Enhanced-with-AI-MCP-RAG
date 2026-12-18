namespace Identity.Application.Commands.RegisterEmployee
{
    using Microsoft.Extensions.Logging;
    using MediatR;

    using Identity.Application.Common;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class RegisterEmployeeCommandHandler : 
        IRequestHandler<RegisterEmployeeCommand, Result<RegisterEmployeeOutputModel>>
    {
        private readonly IIdentity identity;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<RegisterEmployeeCommandHandler> logger;

        public RegisterEmployeeCommandHandler(
            IIdentity identity,
            ICurrentUser currentUser,
            ILogger<RegisterEmployeeCommandHandler> logger)
        {
            this.identity = identity;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result<RegisterEmployeeOutputModel>> Handle(
            RegisterEmployeeCommand request,
            CancellationToken cancellationToken)
        { 
            var result = await identity
                .RegisterEmployee(request, request.RoleId);

            if (result.IsFailure)
            {
                return Result<RegisterEmployeeOutputModel>.Failure(
                    result.Errors.ToArray());
            }

            logger.LogInformation(
                "Employee registered successfully. ActorUserId: " +
                    "{ActorUserId}, TargetUserId: {TargetUserId}, RoleId: {RoleId}",
                currentUser.UserId,
                result.Value.UserId,
                request.RoleId);

            return Result<RegisterEmployeeOutputModel>.Success(
                new RegisterEmployeeOutputModel(result.Value.UserId));
        }
    }
}
