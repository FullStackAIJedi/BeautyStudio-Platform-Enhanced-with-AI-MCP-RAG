namespace Salon.Application.Clients.Queries.Details
{ 
    using MediatR;
    using SharedKernel.Results;

    public class ClientDetailsQuery : IRequest<Result<ClientDetailsOutputModel>>
    {
        public int Id { get; set; }
    }
}
