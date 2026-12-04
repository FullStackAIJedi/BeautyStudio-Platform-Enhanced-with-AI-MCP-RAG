namespace Shop.Application.Products
{ 
    using SharedKernel.Models;
    using SharedKernel.Results;
    using Shop.Application.Products.Queries.Details;
    using Shop.Domain.Models.Products;

    public interface IProductRepository
    {
        Task<Result<Product>> Find(int id, CancellationToken cancellationToken = default);
        Task Save(Product product, CancellationToken cancellationToken = default);
        Task<Result> Delete(int id, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(Specification<Product> specification, int skip = 0, int take = int.MaxValue, CancellationToken cancellationToken = default);
        Task<Result<ProductDetailsOutputModel>> GetDetails(int id, CancellationToken cancellationToken = default);
        Task<Result<int>> Total(Specification<Product> specification, CancellationToken cancellationToken = default);
    }
}
