namespace Identity.Application.Commands.VerifyEmail
{
    using Identity.Application.Common;
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class VerifyEmailCommandHandler
        : IRequestHandler<VerifyEmailCommand, Result>
    {
        private readonly IIdentity identity;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<VerifyEmailCommandHandler> logger;

        public VerifyEmailCommandHandler(
            IIdentity identity,
            ICurrentUser currentUser,
            ILogger<VerifyEmailCommandHandler> logger)
        {
            this.identity = identity;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            VerifyEmailCommand request,
            CancellationToken cancellationToken)
        {
            var result = await this.identity.VerifyEmail(request.UserId);

            if (result.IsSuccess)
            {
                this.logger.LogInformation(
                    "Employee email verified. ActorUserId: {ActorUserId}, TargetUserId: {TargetUserId}",
                    this.currentUser.UserId,
                    request.UserId);
            }

            return result;
        }
    }
}