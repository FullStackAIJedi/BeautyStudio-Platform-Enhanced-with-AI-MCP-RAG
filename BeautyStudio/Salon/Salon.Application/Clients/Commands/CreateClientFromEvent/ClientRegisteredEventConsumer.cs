namespace Salon.Application.Clients.Commands.CreateClientFromEvent
{
    using MediatR; 
    using SharedKernel.Messages;

    public class ClientRegisteredEventConsumer
    {
        private readonly IMediator mediator;
        public ClientRegisteredEventConsumer(IMediator mediator) =>
            this.mediator = mediator;

        public async Task Consume(
            UserRegisteredEvent message,
            CancellationToken cancellationToken)
        {
            var command = new CreateClientFromEventCommand
            {
                UserId = message.UserId, 
                Email = message.Email,
                FirstName = message.FirstName,
                LastName = message.LastName,
                Avatar = message.Avatar,
                PhoneNumber = message.PhoneNumber
            };

            await this.mediator.Send(command, cancellationToken);
        }
    }
}
