namespace Salon.Application.Services.Queries.Details
{  
    using MediatR;
    using SharedKernel.Results;

    public class ServiceDetailsQueryHandler : IRequestHandler<ServiceDetailsQuery, Result<ServiceDetailsOutputModel>>
    {
        private readonly IServiceRepository serviceRepository;

        public ServiceDetailsQueryHandler(IServiceRepository serviceRepository) => this.serviceRepository = serviceRepository;

        public async Task<Result<ServiceDetailsOutputModel>> Handle(ServiceDetailsQuery request, CancellationToken cancellationToken)
            => await this.serviceRepository.GetDetails(request.Id, cancellationToken);
    }
}
