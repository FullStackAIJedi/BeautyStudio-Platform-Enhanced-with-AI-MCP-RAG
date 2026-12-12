namespace Identity.Application.Commands.LoginUser
{
    using System.Diagnostics;
    using Microsoft.Extensions.Logging;

    using MediatR;

    using Identity.Application.Common;
    using SharedKernel.Results;
 
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, Result<LoginSuccessModel>>
    {
        private readonly IIdentity identity;
        private readonly ILogger<LoginUserCommandHandler> logger;
        public LoginUserCommandHandler(
            IIdentity identity,
            ILogger<LoginUserCommandHandler> logger)
        {
            this.identity = identity;
            this.logger = logger;
        }

        public async Task<Result<LoginSuccessModel>> Handle(
            LoginUserCommand request, 
            CancellationToken cancellationToken)
        {
            var result = await this.identity.Login(request);

            var traceId = Activity.Current?.TraceId.ToString();

            if (result.IsFailure)
            {
                this.logger.LogWarning(
                    "User login failed. TraceId: {TraceId}",
                    traceId);

                return result;
            }

            this.logger.LogInformation(
                "User login succeeded. UserId: {UserId}, TraceId: {TraceId}",
                result.Value.UserId,
                traceId);

            return result;
        }
    }
}
