namespace Shop.Infrastructure.Persistence.Repositories
{
     
    using AutoMapper;
    using Microsoft.EntityFrameworkCore;
    using SharedKernel.Models;
    using SharedKernel.Results;
    using Shop.Application.Products;
    using Shop.Application.Products.Queries.Details;
    using Shop.Domain.Models.Products;

    internal class ProductRepository : IProductRepository
    {
        private readonly ShopDbContext db;
        private readonly IMapper mapper;

        public ProductRepository(ShopDbContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        public async Task<Result<Product>> Find(int id, CancellationToken cancellationToken = default)
        {
            var product = await this.db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            return product is null ? Result<Product>.Failure(Error.NotFound("Product.NotFound", "Product not found.")) : Result<Product>.Success(product);
        }

        public async Task Save(Product product, CancellationToken cancellationToken = default)
        {
            if (product.Id == 0) this.db.Products.Add(product);
            else this.db.Products.Update(product);
            await this.db.SaveChangesAsync(cancellationToken);
        }

        public async Task<Result> Delete(int id, CancellationToken cancellationToken = default)
        {
            var product = await this.db.Products.FindAsync(new object[] { id }, cancellationToken);
            if (product == null) return Result.Failure(Error.NotFound("Product.NotFound", "Product not found."));
            this.db.Products.Remove(product);
            await this.db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        public async Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(Specification<Product> specification, int skip = 0, int take = int.MaxValue, CancellationToken cancellationToken = default)
        {
            var listings = await this.mapper.ProjectTo<TOutputModel>(this.db.Products.Where(specification)).Skip(skip).Take(take).ToListAsync(cancellationToken);
            return Result<IEnumerable<TOutputModel>>.Success(listings);
        }

        public async Task<Result<ProductDetailsOutputModel>> GetDetails(int id, CancellationToken cancellationToken = default)
        {
            var details = await this.mapper.ProjectTo<ProductDetailsOutputModel>(this.db.Products.Where(p => p.Id == id)).FirstOrDefaultAsync(cancellationToken);
            return details is null ? Result<ProductDetailsOutputModel>.Failure(Error.NotFound("Product.NotFound", "Product details not found.")) : Result<ProductDetailsOutputModel>.Success(details);
        }

        public async Task<Result<int>> Total(Specification<Product> specification, CancellationToken cancellationToken = default)
            => Result<int>.Success(await this.db.Products.Where(specification).CountAsync(cancellationToken));
    }
}
