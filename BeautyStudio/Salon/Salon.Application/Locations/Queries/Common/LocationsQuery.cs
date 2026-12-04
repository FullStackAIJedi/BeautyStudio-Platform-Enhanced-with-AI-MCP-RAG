namespace Salon.Application.Locations.Queries.Common
{
    using Salon.Domain.Models.Locations;
    using Salon.Domain.Specifications.Locations;
    using SharedKernel.Models;
    using SharedKernel.Results;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    public abstract class LocationsQuery
    {
        protected const int LocationsPerPage = 20;

        public string? City { get; set; }
        public string? Country { get; set; }
        public bool? IsAvailable { get; set; }
        public string? Search { get; set; }
        public int Page { get; set; } = 1;

        public abstract class LocationsQueryHandler
        {
            private readonly ILocationRepository locationRepository; 
            protected LocationsQueryHandler(ILocationRepository locationRepository)
                => this.locationRepository = locationRepository;

            protected async Task<Result<IEnumerable<TOutputModel>>> GetLocationListings<TOutputModel>(
                LocationsQuery request,
                CancellationToken cancellationToken = default)
            {
                var specification = this.GetSpecification(request);
                var skip = (request.Page - 1) * LocationsPerPage;

                return await this.locationRepository.GetListings<TOutputModel>(
                    specification, skip, LocationsPerPage, cancellationToken);
            }

            protected async Task<Result<int>> GetTotalPages(
                LocationsQuery request,
                CancellationToken cancellationToken = default)
            {
                var specification = this.GetSpecification(request);
                var totalResult = await this.locationRepository.Total(specification, cancellationToken);

                if (totalResult.IsFailure)
                    return Result<int>.Failure(totalResult.Errors.ToArray());

                var totalPages = (int)Math.Ceiling((double)totalResult.Value / LocationsPerPage);
                return Result<int>.Success(totalPages);
            }

            private Specification<Location> GetSpecification(LocationsQuery request)
                => new LocationByCitySpecification(request.City)
                    .And(new LocationByCountrySpecification(request.Country))
                    .And(new LocationByAvailabilitySpecification(request.IsAvailable))
                    .And(new LocationByNameSpecification(request.Search));
        }
    }
}