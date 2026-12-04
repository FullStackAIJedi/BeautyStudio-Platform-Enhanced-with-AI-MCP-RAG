namespace Salon.Application.Locations.Commands.Delete
{ 
    using MediatR;
    using SharedKernel.Results;

    public class DeleteLocationCommand : IRequest<Result>
    {
        public int Id { get; set; }
    }
}
