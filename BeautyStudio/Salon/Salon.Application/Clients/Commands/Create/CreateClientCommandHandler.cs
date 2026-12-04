namespace Salon.Application.Clients.Commands.Create
{
    using Microsoft.Extensions.Logging;
    using MediatR;
 
    using Salon.Domain.Factories.Clients;
    using SharedKernel.Results;
 
    public class CreateClientCommandHandler : 
        IRequestHandler<CreateClientCommand, Result<int>>
    {
        private readonly IClientRepository clientRepository;
        private readonly ILogger<CreateClientCommandHandler> _logger;

        public CreateClientCommandHandler(
            IClientRepository clientRepository, 
            ILogger<CreateClientCommandHandler> logger)
        {
            this.clientRepository = clientRepository;
            _logger = logger;
        }

        public async Task<Result<int>> Handle(
            CreateClientCommand request, 
            CancellationToken cancellationToken)
        {
            var existingResult = await this.clientRepository.FindByUserId(request.UserId, cancellationToken);
            if (existingResult.IsSuccess)
                return Result<int>.Failure(Error.Conflict("Client.AlreadyExists", "Client already exists."));

            var client = new ClientFactory()
                .WithUserId(request.UserId)
                .WithFirstName(request.FirstName)
                .WithLastName(request.LastName)
                .WithEmail(request.Email)
                .WithPhone(request.Phone)
                .Build();

            await this.clientRepository.Save(client, cancellationToken);

            _logger.LogInformation("Client created manually for UserId {UserId}", request.UserId);
            return Result<int>.Success(client.Id);
        }
    }
}
