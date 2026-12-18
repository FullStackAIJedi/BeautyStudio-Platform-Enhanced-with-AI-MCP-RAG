namespace Salon.Application.Services.Queries.GetServices
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    using MediatR;
     
    using SharedKernel.Results;

    public class GetServicesQueryHandler
        : IRequestHandler<GetServicesQuery, Result<ServicesOutputModel>>
    {
        private const int PageSize = 10;
        private readonly IServiceRepository serviceRepository;

        public GetServicesQueryHandler(
            IServiceRepository serviceRepository)
                => this.serviceRepository = serviceRepository;

        public async Task<Result<ServicesOutputModel>> Handle(
            GetServicesQuery request,
            CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.Page);

            var output = await serviceRepository.GetServices(
                page,
                PageSize,
                request.Search,
                cancellationToken);

            return Result<ServicesOutputModel>.Success(output);
        }
    }
}
