namespace Shop.Application.Products.Queries.Search
{
     
    using MediatR;
    using SharedKernel.Results;
    using Shop.Domain.Specifications.Products;

    public class SearchProductsQueryHandler : IRequestHandler<SearchProductsQuery, Result<SearchProductsOutputModel>>
    {
        private const int ProductsPerPage = 20;
        private readonly IProductRepository productRepository;

        public SearchProductsQueryHandler(IProductRepository productRepository) => this.productRepository = productRepository;

        public async Task<Result<SearchProductsOutputModel>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
        {
            var specification = new ProductByNameSpecification(request.Search)
                .And(new ProductOnlyActiveSpecification(request.OnlyActive));

            var skip = (request.Page - 1) * ProductsPerPage;

            var listingsResult = await this.productRepository.GetListings<ProductOutputModel>(specification, skip, ProductsPerPage, cancellationToken);
            var totalResult = await this.productRepository.Total(specification, cancellationToken);

            if (listingsResult.IsFailure) return Result<SearchProductsOutputModel>.Failure(listingsResult.Errors.ToArray());
            if (totalResult.IsFailure) return Result<SearchProductsOutputModel>.Failure(totalResult.Errors.ToArray());

            var totalPages = (int)Math.Ceiling((double)totalResult.Value / ProductsPerPage);

            return Result<SearchProductsOutputModel>.Success(new SearchProductsOutputModel(listingsResult.Value, request.Page, totalPages));
        }
    }
}
