namespace Salon.Application.Clients.Queries.Details
{
     
    using MediatR;
    using SharedKernel.Results;

    public class ClientDetailsQueryHandler : IRequestHandler<ClientDetailsQuery, Result<ClientDetailsOutputModel>>
    {
        private readonly IClientRepository clientRepository;

        public ClientDetailsQueryHandler(IClientRepository clientRepository) => this.clientRepository = clientRepository;

        public async Task<Result<ClientDetailsOutputModel>> Handle(ClientDetailsQuery request, CancellationToken cancellationToken)
            => await this.clientRepository.GetDetails(request.Id, cancellationToken);
    }
}
