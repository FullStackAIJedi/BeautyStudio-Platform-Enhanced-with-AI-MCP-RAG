namespace Identity.Application.Commands.RegisterClient
{ 
    using Microsoft.Extensions.Logging;
    using MediatR;

    using Identity.Application.Common;
    using SharedKernel.Results;

    public class RegisterClientCommandHandler 
        : IRequestHandler<RegisterClientCommand, Result<RegisterClientOutputModel>>
    {
        private readonly IIdentity identity;
        private readonly ILogger<RegisterClientCommandHandler> logger;

        public RegisterClientCommandHandler(
            IIdentity identity,
            ILogger<RegisterClientCommandHandler> logger)
        {
            this.identity = identity;
            this.logger = logger;
        }
        public async Task<Result<RegisterClientOutputModel>> Handle(
            RegisterClientCommand request,
            CancellationToken cancellationToken)
        {
            var result = await this.identity.RegisterClient(request);

            if (result.IsFailure)
            {
                return Result<RegisterClientOutputModel>.Failure(
                    result.Errors.ToArray());
            }

            this.logger.LogInformation(
                "Client registered successfully. UserId: {UserId}",
                result.Value.UserId);

            return Result<RegisterClientOutputModel>.Success(
                new RegisterClientOutputModel(result.Value.UserId));
        }
    }
}
