namespace Salon.Application.Clients.Commands.UpdateNotes
{ 
    using MediatR;
    using Microsoft.Extensions.Logging;
    using SharedKernel.Results;
    using SharedKernel.Security;

    public class UpdateClientNotesCommandHandler : IRequestHandler<UpdateClientNotesCommand, Result>
    {
        private readonly IClientRepository clientRepository;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<UpdateClientNotesCommandHandler> logger;

        public UpdateClientNotesCommandHandler(
            IClientRepository clientRepository,
            ICurrentUser currentUser,
            ILogger<UpdateClientNotesCommandHandler> logger)
        {
            this.clientRepository = clientRepository;
            this.currentUser = currentUser;
            this.logger = logger;
        }

        public async Task<Result> Handle(
            UpdateClientNotesCommand request,
            CancellationToken cancellationToken)
        {
            var findResult = await this.clientRepository.Find(
                request.ClientId,
                cancellationToken);

            if (findResult.IsFailure)
                return findResult;

            var client = findResult.Value;
            client.UpdateNotes(request.Notes);

            await this.clientRepository.Save(client, cancellationToken);

            this.logger.LogInformation(
                "Client notes updated. ActorUserId: {ActorUserId}, ClientId: {ClientId}",
                this.currentUser.UserId,
                request.ClientId);

            return Result.Success();
        }
    }
}