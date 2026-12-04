namespace Shop.Infrastructure.Persistence.Repositories
{
     
    using AutoMapper; 
    using Microsoft.EntityFrameworkCore;
    using SharedKernel.Models;
    using SharedKernel.Results;
    using Shop.Application.Carts;
    using Shop.Domain.Factories.Carts;
    using Shop.Domain.Models.Carts;

    internal class CartRepository : ICartRepository
    {
        private readonly ShopDbContext db;
        private readonly IMapper mapper;
        private readonly ICartFactory cartFactory;

        public CartRepository(ShopDbContext db, IMapper mapper, ICartFactory cartFactory)
        {
            this.db = db;
            this.mapper = mapper;
            this.cartFactory = cartFactory;
        }

        public async Task<Result<Cart>> FindActiveByUser(int userId, CancellationToken cancellationToken = default)
        {
            var cart = await this.db.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId && c.Status == CartStatus.Active, cancellationToken);

            return cart is null
                ? Result<Cart>.Failure(Error.NotFound("Cart.NotFound", "Active cart not found."))
                : Result<Cart>.Success(cart);
        }

        public async Task<Result<Cart>> CreateForUser(int userId, CancellationToken cancellationToken = default)
        {
            var cart = this.cartFactory.WithUser(userId).Build();
            this.db.Carts.Add(cart);
            await this.db.SaveChangesAsync(cancellationToken);
            return Result<Cart>.Success(cart);
        }

        public async Task<Result> Save(Cart cart, CancellationToken cancellationToken = default)
        {
            this.db.Carts.Update(cart);
            await this.db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        public async Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(Specification<Cart> specification, int skip = 0, int take = int.MaxValue, CancellationToken cancellationToken = default)
        {
            var listings = await this.mapper.ProjectTo<TOutputModel>(this.db.Carts.Where(specification))
                .Skip(skip).Take(take).ToListAsync(cancellationToken);
            return Result<IEnumerable<TOutputModel>>.Success(listings);
        }

        public async Task<Result<int>> Total(Specification<Cart> specification, CancellationToken cancellationToken = default)
            => Result<int>.Success(await this.db.Carts.Where(specification).CountAsync(cancellationToken));

        public async Task<Result<Cart>> Find(int id, CancellationToken cancellationToken = default)
        {
            var cart = await this.db.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            return cart is null
                ? Result<Cart>.Failure(Error.NotFound("Cart.NotFound", "Cart not found."))
                : Result<Cart>.Success(cart);
        }
    }
}
