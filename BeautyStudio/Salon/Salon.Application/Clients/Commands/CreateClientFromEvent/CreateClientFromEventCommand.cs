namespace Salon.Application.Clients.Commands.CreateClientFromEvent
{
    using MediatR;
    using SharedKernel.Results;

    public class CreateClientFromEventCommand : IRequest<Result>
    {
        public int UserId { get; set; } 
        public string Email { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public string? Avatar { get; set; }
    }
}
