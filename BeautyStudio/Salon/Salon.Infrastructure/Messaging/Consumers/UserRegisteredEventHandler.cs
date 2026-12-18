namespace Salon.Infrastructure.Messaging.Consumers
{
    using MassTransit;
    using MediatR;

    using Salon.Application.Clients.Commands.CreateClientFromEvent;
    using SharedKernel.Messages;

    public class UserRegisteredEventHandler 
        : IConsumer<UserRegisteredEvent>
    {
        private readonly IMediator _mediator;
        public UserRegisteredEventHandler(IMediator mediator) 
            => _mediator = mediator;

        public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
        {
            var evt = context.Message; 
            await _mediator.Send(
                new CreateClientFromEventCommand
                {
                    UserId = evt.UserId, 
                    Email = evt.Email,
                    FirstName = evt.FirstName,
                    LastName = evt.LastName,
                    Avatar = evt.Avatar,
                    PhoneNumber = evt.PhoneNumber
                }, context.CancellationToken);
        }
    }
}
