namespace Salon.Application.Clients.Commands.UpdateMyProfile
{
    
    using MediatR;
    using SharedKernel.Results;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Security;

    public class UpdateMyClientProfileCommandHandler : 
        IRequestHandler<UpdateMyClientProfileCommand, Result>
    {
        private readonly IClientRepository clientRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<UpdateMyClientProfileCommandHandler> logger;

        public UpdateMyClientProfileCommandHandler(
            IClientRepository clientRepository,
            ICurrentUser currentUser,
            ILogger<UpdateMyClientProfileCommandHandler> logger)
        {
            this.clientRepository = clientRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            UpdateMyClientProfileCommand request,
            CancellationToken cancellationToken)
        {
            var clientResult = await this.clientRepository.FindByUserId(
                this.currentUser.UserId,
                cancellationToken);

            if (clientResult.IsFailure)
                return clientResult;

            var client = clientResult.Value;

            client.UpdateProfile(
                request.FirstName,
                request.LastName,
                request.Avatar ?? string.Empty,
                request.Phone);

            // ... other updates

            await this.clientRepository.Save(client, cancellationToken);

            this.logger.LogInformation(
                "Client profile updated. ActorUserId: {ActorUserId}, ClientId: {ClientId}",
                this.currentUser.UserId,
                client.Id);

            return Result.Success();
        }
    }
}
