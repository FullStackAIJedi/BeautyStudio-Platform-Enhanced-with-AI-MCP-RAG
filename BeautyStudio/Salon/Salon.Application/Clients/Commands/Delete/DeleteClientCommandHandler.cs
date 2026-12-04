namespace Salon.Application.Clients.Commands.Delete
{
    using Microsoft.Extensions.Logging;
    using MediatR;

    using SharedKernel.Results;

    public class DeleteClientCommandHandler : 
        IRequestHandler<DeleteClientCommand, Result>
    {
        private readonly IClientRepository clientRepository;
        private readonly ILogger<DeleteClientCommandHandler> _logger;

        public DeleteClientCommandHandler(
            IClientRepository clientRepository, 
            ILogger<DeleteClientCommandHandler> logger)
        {
            this.clientRepository = clientRepository;
            _logger = logger;
        }

        public async Task<Result> Handle(
            DeleteClientCommand request, 
            CancellationToken cancellationToken)
        {
            var clientResult = 
                await this.clientRepository
                .Find(request.ClientId, cancellationToken);

            if (clientResult.IsFailure) return clientResult; 

            await this.clientRepository
                .Delete(request.ClientId, cancellationToken);

            _logger.LogInformation(
                "Client {ClientId} deleted from Salon database", 
                request.ClientId);

            return Result.Success();
        }
    }
}
