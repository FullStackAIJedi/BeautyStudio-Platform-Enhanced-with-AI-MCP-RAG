namespace Shop.Application.Products.Queries.Details
{ 
    using MediatR;
    using SharedKernel.Results;

    public class ProductDetailsQuery : IRequest<Result<ProductDetailsOutputModel>>
    {
        public int Id { get; set; }
    }
}
