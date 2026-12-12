namespace Salon.Application.Categories.Queries.Search
{
     
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Salon.Domain.Specifications.Categories;
    using SharedKernel.Results;

    public class SearchCategoriesQueryHandler : 
        IRequestHandler<SearchCategoriesQuery, Result<SearchCategoriesOutputModel>>
    {
        private const int CategoriesPerPage = 20;
        private readonly ICategoryRepository categoryRepository;
        private readonly ILogger<SearchCategoriesQueryHandler> _logger;

        public SearchCategoriesQueryHandler(
            ICategoryRepository categoryRepository, 
            ILogger<SearchCategoriesQueryHandler> logger)
        {
            this.categoryRepository = categoryRepository;
            _logger = logger;
        }

        public async Task<Result<SearchCategoriesOutputModel>> Handle(
            SearchCategoriesQuery request, 
            CancellationToken cancellationToken)
        {
            var spec = new CategoryByNameSpecification(request.Search)
                .And(new CategoryOnlyActiveSpecification(request.OnlyActive));

            var skip = (request.Page - 1) * CategoriesPerPage;

            var listingsResult = await categoryRepository
                .GetListings<CategoryOutputModel>(
                spec, 
                skip, 
                CategoriesPerPage, 
                cancellationToken);

            var totalResult = await categoryRepository
                .Total(spec, cancellationToken);

            if (listingsResult.IsFailure) 
                return Result<SearchCategoriesOutputModel>
                    .Failure(listingsResult.Errors.ToArray());

            if (totalResult.IsFailure) 
                return Result<SearchCategoriesOutputModel>
                    .Failure(totalResult.Errors.ToArray());

            var totalPages = (int)Math.Ceiling((double)totalResult.Value / CategoriesPerPage);

            return Result<SearchCategoriesOutputModel>
                .Success(new SearchCategoriesOutputModel(
                    listingsResult.Value, 
                    request.Page, 
                    totalPages));
        }
    }
}
