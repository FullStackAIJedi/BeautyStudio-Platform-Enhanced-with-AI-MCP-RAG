namespace Salon.Application.Clients.Commands.Create
{
    using MediatR;
    using SharedKernel.Results;

     public class CreateClientCommand : IRequest<Result<int>>
    {
        public int UserId { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}
