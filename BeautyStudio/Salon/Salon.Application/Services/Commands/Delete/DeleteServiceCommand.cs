namespace Salon.Application.Services.Commands.Delete
{ 
    using MediatR;
    using SharedKernel.Results;

    public class DeleteServiceCommand : IRequest<Result>
    {
        public int Id { get; set; }
    }
}
