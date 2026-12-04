namespace Salon.Application.Clients.Commands.CreateClientFromEvent
{
    using Microsoft.Extensions.Logging; 
    using MediatR;
 
    using Salon.Domain.Factories.Clients; 
    using SharedKernel.Results;

    public class CreateClientFromEventCommandHandler : 
        IRequestHandler<CreateClientFromEventCommand, Result>
    {
        private readonly IClientRepository clientRepository;
        private readonly ILogger<CreateClientFromEventCommandHandler> _logger;

        public CreateClientFromEventCommandHandler(
            IClientRepository clientRepository, 
            ILogger<CreateClientFromEventCommandHandler> logger)
        {
            clientRepository = clientRepository;
            _logger = logger;
        }

        public async Task<Result> Handle(
            CreateClientFromEventCommand request, 
            CancellationToken cancellationToken)
        { 
            var existingResult = 
                await clientRepository
                .FindByUserId(request.UserId, cancellationToken);

            if (existingResult.IsSuccess)
            {
                _logger.LogInformation(
                    "Client with UserId {UserId} already exists. Skipping creation.", 
                    request.UserId);

                return Result.Success();
            }

            var client = new ClientFactory()
                .WithUserId(request.UserId)
                .WithFirstName(request.FirstName)
                .WithLastName(request.LastName)
                .WithEmail(request.Email)
                .WithPhone(request.PhoneNumber)
                .WithAvatar(request.Avatar)
                .Build();

            await clientRepository.Save(client, cancellationToken);

            _logger.LogInformation(
                "Client successfully created from event for UserId {UserId}", 
                request.UserId);

            return Result.Success();
        }
    }
}
