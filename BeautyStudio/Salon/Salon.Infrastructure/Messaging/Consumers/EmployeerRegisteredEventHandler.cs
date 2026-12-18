namespace Salon.Infrastructure.Messaging.Consumers
{
    using MassTransit;
    using MediatR;
     
    using Salon.Application.Employees.Commands.CreateEmployeeFromEvent;
    using SharedKernel.Messages;

    public class EmployeeRegisteredEventHandler : 
        IConsumer<EmployeeRegisteredEvent>
    {
        private readonly IMediator _mediator;
        public EmployeeRegisteredEventHandler(IMediator mediator) 
            => _mediator = mediator;
         
        public async Task Consume(ConsumeContext<EmployeeRegisteredEvent> context)
        {
            var evt = context.Message;
            Console.WriteLine($"[Consumer] RECEIVED EmployeeRegisteredEvent " +
                $"UserId={evt.UserId} RoleId={evt.RoleId} " +
                $"Email={evt.Email} FirstName={evt.FirstName}");

            try
            {
                Console.WriteLine($"[Consumer] Sending " +
                    $"CreateEmployeeFromEventCommand " +
                    $"UserId={evt.UserId} RoleId={evt.RoleId}");

                await _mediator.Send(new CreateEmployeeFromEventCommand
                {
                    UserId = evt.UserId,
                    RoleId = evt.RoleId,
                    LocationId = evt.LocationId, 
                    Email = evt.Email,
                    FirstName = evt.FirstName,
                    LastName = evt.LastName,
                    UserName = evt.UserName,
                    Avatar = evt.Avatar,
                    PhoneNumber = evt.PhoneNumber
                }, context.CancellationToken);

                Console.WriteLine($"[Consumer] " +
                    $"Command SENT OK UserId={evt.UserId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Consumer] Command " +
                    $"FAILED UserId={evt.UserId} Ex={ex}");
                throw;
            }
        }
    }
}
