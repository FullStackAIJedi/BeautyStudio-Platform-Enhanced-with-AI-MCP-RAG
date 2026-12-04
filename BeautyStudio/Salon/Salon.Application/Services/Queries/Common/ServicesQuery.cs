namespace Salon.Application.Services.Queries.Common
{
    using Salon.Domain.Models.Services;
    using Salon.Domain.Specifications.Services;
    using Salon.Application.Services;
    using SharedKernel.Models;
    using SharedKernel.Results;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    public abstract class ServicesQuery
    {
        protected const int ServicesPerPage = 10;

        public int? CategoryId { get; set; }
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public string? Order { get; set; }
        public int Page { get; set; } = 1;

        public abstract class ServicesQueryHandler
        {
            private readonly IServiceRepository serviceRepository;
            protected ServicesQueryHandler(IServiceRepository serviceRepository)
                => this.serviceRepository = serviceRepository;

            protected async Task<Result<IEnumerable<TOutputModel>>> GetServiceListings<TOutputModel>(
                ServicesQuery request,
                CancellationToken cancellationToken = default)
            {
                var specification = this.GetSpecification(request);
                var skip = (request.Page - 1) * ServicesPerPage;

                return await this.serviceRepository.GetListings<TOutputModel>(
                    specification,
                    skip,
                    ServicesPerPage,
                    cancellationToken);
            }

            protected async Task<Result<int>> GetTotalPages(
                ServicesQuery request,
                CancellationToken cancellationToken = default)
            {
                var specification = this.GetSpecification(request);
                var totalResult = await this.serviceRepository.Total(specification, cancellationToken);

                if (totalResult.IsFailure)
                    return Result<int>.Failure(totalResult.Errors.ToArray());

                var totalPages = (int)Math.Ceiling((double)totalResult.Value / ServicesPerPage);
                return Result<int>.Success(totalPages);
            }

            private Specification<Service> GetSpecification(ServicesQuery request)
                => new ServiceByCategorySpecification(request.CategoryId)
                    .And(new ServiceByNameSpecification(request.Search));
        }
    }
}
