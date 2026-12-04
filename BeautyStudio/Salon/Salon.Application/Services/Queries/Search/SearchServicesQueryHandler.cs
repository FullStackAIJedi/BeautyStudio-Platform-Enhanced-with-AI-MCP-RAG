namespace Salon.Application.Services.Queries.Search
{ 
    using MediatR; 
    using Salon.Application.Services.Queries.Common;
    using Salon.Domain.Specifications.Services;
    using SharedKernel.Results;

    public class SearchServicesQueryHandler : 
        IRequestHandler<SearchServicesQuery, Result<SearchServicesOutputModel>>
    {
        private const int ServicesPerPage = 10;
        private readonly IServiceRepository serviceRepository; 
        public SearchServicesQueryHandler(IServiceRepository serviceRepository) 
            => this.serviceRepository = serviceRepository;
     
        public async Task<Result<SearchServicesOutputModel>> Handle(
            SearchServicesQuery request, 
            CancellationToken cancellationToken)
        {
            var spec = new ServiceByNameSpecification(request.Search);
            var skip = (request.Page - 1) * ServicesPerPage;

            var listingsResult = await this.serviceRepository
                .GetListings<ServiceOutputModel>(spec, skip, ServicesPerPage, cancellationToken);

            var totalResult = await this.serviceRepository.Total(spec, cancellationToken);

            if (listingsResult.IsFailure) return Result<SearchServicesOutputModel>
                    .Failure(listingsResult.Errors.ToArray());

            if (totalResult.IsFailure) return Result<SearchServicesOutputModel>
                    .Failure(totalResult.Errors.ToArray());

            var totalPages = (int)Math.Ceiling(
                (double)totalResult.Value / ServicesPerPage);

            return Result<SearchServicesOutputModel>
                .Success(new SearchServicesOutputModel(
                    listingsResult.Value, 
                    request.Page, 
                    totalPages));
        }
    }
}
