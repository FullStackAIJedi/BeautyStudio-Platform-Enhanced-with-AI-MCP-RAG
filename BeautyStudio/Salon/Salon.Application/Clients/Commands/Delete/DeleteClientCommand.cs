namespace Salon.Application.Clients.Commands.Delete
{
    using MediatR;
    using SharedKernel.Results;

    public class DeleteClientCommand : IRequest<Result>
    {
        public int ClientId { get; set; }
    }
}
