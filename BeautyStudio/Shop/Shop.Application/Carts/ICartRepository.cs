namespace Shop.Application.Carts
{ 
    using SharedKernel.Models;
    using SharedKernel.Results;
    using Shop.Domain.Models.Carts;

    public interface ICartRepository
    {
        Task<Result<Cart>> Find(int id, CancellationToken cancellationToken = default);
        Task<Result<Cart>> FindActiveByUser(int userId, CancellationToken cancellationToken = default);
        Task<Result<Cart>> CreateForUser(int userId, CancellationToken cancellationToken = default);
        Task<Result> Save(Cart cart, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(Specification<Cart> specification, int skip = 0, int take = int.MaxValue, CancellationToken cancellationToken = default);
        Task<Result<int>> Total(Specification<Cart> specification, CancellationToken cancellationToken = default);
    }
}
