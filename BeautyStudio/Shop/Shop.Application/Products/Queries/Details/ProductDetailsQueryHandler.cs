namespace Shop.Application.Products.Queries.Details
{ 
    using MediatR;
    using SharedKernel.Results;

    public class ProductDetailsQueryHandler : IRequestHandler<ProductDetailsQuery, Result<ProductDetailsOutputModel>>
    {
        private readonly IProductRepository productRepository;
        public ProductDetailsQueryHandler(IProductRepository productRepository) => this.productRepository = productRepository;

        public async Task<Result<ProductDetailsOutputModel>> Handle(ProductDetailsQuery request, CancellationToken cancellationToken)
            => await this.productRepository.GetDetails(request.Id, cancellationToken);
    }
}
