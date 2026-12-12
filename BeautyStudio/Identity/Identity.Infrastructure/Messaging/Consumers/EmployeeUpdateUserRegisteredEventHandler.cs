//namespace Identity.Infrastructure.Messaging.Consumers
//{
//    using MassTransit;
//    using MediatR;

//    using Identity.Application.Commands.EditProfile;
//    using SharedKernel.Messages;

//    internal class EmployeeUpdateUserRegisteredEventHandler :
//        IConsumer<EmployeeUpdateUserRegisteredEvent>
//    {
//        private readonly IMediator _mediator;
//        public EmployeeUpdateUserRegisteredEventHandler(IMediator mediator)
//            => _mediator = mediator;

//        public async Task Consume(ConsumeContext<EmployeeUpdateUserRegisteredEvent> context)
//        {
//            var evt = context.Message;

//            try
//            {
//                Console.WriteLine($"[Consumer] Sending CreateEmployeeFromEventCommand UserId={evt.UserId}");
//                await _mediator.Send(new EditProfileCommand
//                { 
//                    FirstName = evt.FirstName,
//                    LastName = evt.LastName,
//                    Avatar = evt.Avatar,
//                    PhoneNumber = evt.PhoneNumber,
//                    Email = evt.Email,
//                    UserName = evt.UserName
//                }, context.CancellationToken);
//                Console.WriteLine($"[Consumer] Command SENT OK UserId={evt.UserId}");
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"[Consumer] Command FAILED UserId={evt.UserId} Ex={ex}");
//                throw;
//            }
//        }
//    }
//}


namespace Identity.Infrastructure.Messaging.Consumers
{
    using MassTransit;
    using MediatR;

    using Identity.Application.Commands.EditProfile;
    using SharedKernel.Messages;

    internal class EmployeeUpdateUserRegisteredEventHandler :
        IConsumer<EmployeeUpdateUserRegisteredEvent>
    {
        private readonly IMediator _mediator;

        public EmployeeUpdateUserRegisteredEventHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Consume(
            ConsumeContext<EmployeeUpdateUserRegisteredEvent> context)
        {
            var evt = context.Message;

            Console.WriteLine("");
            Console.WriteLine("==============================================");
            Console.WriteLine("[IDENTITY] EVENT RECEIVED FROM RABBITMQ");
            Console.WriteLine($"MessageId: {context.MessageId}");
            Console.WriteLine($"CorrelationId: {context.CorrelationId}");
            Console.WriteLine($"UserId: {evt.UserId}");
            Console.WriteLine($"Email: {evt.Email}");
            Console.WriteLine($"FirstName: {evt.FirstName}");
            Console.WriteLine($"LastName: {evt.LastName}");
            Console.WriteLine($"UserName: {evt.UserName}");
            Console.WriteLine("==============================================");
            Console.WriteLine("[IDENTITY CONSUMER] EVENT RECEIVED");

            Console.WriteLine($"[IDENTITY CONSUMER] Event UserId={evt.UserId}");
            Console.WriteLine($"[IDENTITY CONSUMER] Email={evt.Email}");
            Console.WriteLine($"[IDENTITY CONSUMER] UserName={evt.UserName}");
            try
            {
                Console.WriteLine(
                    $"[IDENTITY] SENDING EditProfileCommand | UserId: {evt.UserId}");

                var command = new EditProfileCommand
                {
                    UserId = evt.UserId,
                    FirstName = evt.FirstName,
                    LastName = evt.LastName,
                    Avatar = evt.Avatar,
                    PhoneNumber = evt.PhoneNumber,
                    Email = evt.Email,
                    UserName = evt.UserName
                };

                await _mediator.Send(
                    command,
                    context.CancellationToken);

                Console.WriteLine(
                    $"[IDENTITY] EditProfileCommand SUCCESS | UserId: {evt.UserId}");

                Console.WriteLine(
                    $"[IDENTITY] EVENT PROCESSED SUCCESSFULLY | UserId: {evt.UserId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("==============================================");
                Console.WriteLine("[IDENTITY] EVENT PROCESSING FAILED");
                Console.WriteLine($"UserId: {evt.UserId}");
                Console.WriteLine($"Exception: {ex}");
                Console.WriteLine("==============================================");

                throw;
            }
        }
    }
}

