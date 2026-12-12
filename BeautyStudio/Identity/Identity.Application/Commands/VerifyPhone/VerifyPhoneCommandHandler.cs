namespace Identity.Application.Commands.VerifyPhone
{
    using Identity.Application.Common;
    using MediatR;
    using Microsoft.Extensions.Logging;

    using SharedKernel.Results;
    using SharedKernel.Security;

    public class VerifyPhoneCommandHandler
        : IRequestHandler<VerifyPhoneCommand, Result>
    {
        private readonly IIdentity identity;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<VerifyPhoneCommandHandler> logger;

        public VerifyPhoneCommandHandler(
            IIdentity identity,
            ICurrentUser currentUser,
            ILogger<VerifyPhoneCommandHandler> logger)
        {
            this.identity = identity;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            VerifyPhoneCommand request,
            CancellationToken cancellationToken)
        {
            var result = await this.identity.VerifyPhone(request.UserId);

            if (result.IsSuccess)
            {
                this.logger.LogInformation(
                    "Employee phone verified. ActorUserId: {ActorUserId}, TargetUserId: {TargetUserId}",
                    this.currentUser.UserId,
                    request.UserId);
            }

            return result;
        }
    }
}